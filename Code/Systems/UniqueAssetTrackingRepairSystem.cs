// <copyright file="UniqueAssetTrackingRepairSystem.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

namespace UniqueBuildings
{
    using System.Collections.Generic;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Common;
    using Game.Prefabs;
    using Game.Tools;
    using Game.UI.InGame;
    using Unity.Collections;
    using Unity.Entities;

    // Vanilla tracks Unique assets by prefab in a set, not by copy count.
    // If one of several copies is deleted, repair only that prefab's entry.
    public sealed partial class UniqueAssetTrackingRepairSystem : GameSystemBase
    {
        private EntityQuery m_DeletedQuery;
        private EntityQuery m_LiveQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_DeletedQuery = GetEntityQuery(
                ComponentType.ReadOnly<Game.Objects.UniqueObject>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.ReadOnly<Deleted>(),
                ComponentType.Exclude<Temp>());
            m_LiveQuery = GetEntityQuery(
                ComponentType.ReadOnly<Game.Objects.UniqueObject>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Temp>());
            RequireForUpdate(m_DeletedQuery);
        }

        protected override void OnUpdate()
        {
            try
            {
                UniqueAssetTrackingSystem? tracking =
                    World.GetExistingSystemManaged<UniqueAssetTrackingSystem>();
                if (tracking == null || !tracking.placedUniqueAssets.IsCreated)
                    return;

                using NativeArray<PrefabRef> deleted =
                    m_DeletedQuery.ToComponentDataArray<PrefabRef>(Allocator.Temp);
                HashSet<Entity> affected = new();
                foreach (PrefabRef prefab in deleted)
                    affected.Add(prefab.m_Prefab);

                using NativeArray<PrefabRef> live =
                    m_LiveQuery.ToComponentDataArray<PrefabRef>(Allocator.Temp);
                NativeParallelHashSet<Entity> tracked = tracking.placedUniqueAssets;
                foreach (PrefabRef prefab in live)
                {
                    Entity entity = prefab.m_Prefab;
                    if (affected.Remove(entity) && tracked.Add(entity))
                        tracking.EventUniqueAssetStatusChanged?.Invoke(entity, true);
                }
            }
            catch (System.Exception ex)
            {
                LogUtils.WarnOnce("unique-tracking-repair",
                    () => $"{Mod.ModTag} Unique toolbar tracking repair failed: {ex.Message}", ex);
            }
        }
    }
}
