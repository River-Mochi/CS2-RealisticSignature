// <copyright file="UniquePlacementSystem.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/UniquePlacementSystem.cs
// One-shot Unique placement-rule reconciliation for all placeable Unique prefabs.

namespace UniqueBuildings
{
    using System.Collections.Generic;
    using Colossal.Serialization.Entities;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Common;
    using Game.Tools;
    using Game.Objects;
    using Game.Prefabs;
    using Game.SceneFlow;
    using Game.UI.InGame;
    using Unity.Collections;
    using Unity.Entities;

    public sealed partial class UniquePlacementSystem : GameSystemBase
    {
        private EntityQuery m_PlaceablePrefabQuery;
        private EntityQuery m_PlacedUniqueQuery;
        private readonly HashSet<Entity> m_PlacedUniquePrefabs = new();

        // All prefabs we know are normally Unique.
        private readonly HashSet<Entity> m_KnownUniquePrefabs = new();

        // Only flags actually removed by this mod.
        private readonly HashSet<Entity> m_UniqueRemovedByUs = new();

        private Entity m_LastCheckedBuildingPrefab;
        private bool m_HasLastCheckedBuildingPrefab;
        private bool m_LastCheckedBuildingIsUnique;

        private bool m_ReconcileRequested;
        private bool m_RequestedAllowMultiple;
        private string m_RequestReason = string.Empty;

        protected override void OnCreate()
        {
            base.OnCreate();

            // Intentionally broad, matching game's PlaceableObjectData
            // Unique flag rather than restricting this feature to buildings.
            m_PlaceablePrefabQuery = GetEntityQuery(
                ComponentType.ReadWrite<PlaceableObjectData>());

            m_PlacedUniqueQuery = GetEntityQuery(
                ComponentType.ReadOnly<Game.Objects.UniqueObject>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Temp>());

            Enabled = false;
        }

        protected override void OnGameLoaded(Context serializationContext)
        {
            base.OnGameLoaded(serializationContext);

            m_KnownUniquePrefabs.Clear();
            m_UniqueRemovedByUs.Clear();
            m_PlacedUniquePrefabs.Clear();
            m_HasLastCheckedBuildingPrefab = false;

            ToggleableOverlaysCompatibility.Invalidate();

            UniquePlacementState.Clear();

            ScheduleReconcile(
                Mod.Setting?.AllowMultipleUniqueBuildings ?? true,
                "city load");

            try
            {
                ToggleableOverlaysCompatibility.Initialize();
            }
            catch (System.Exception ex)
            {
                LogUtils.Warn(
                    $"{Mod.ModTag} Could not watch mod-set changes.", ex);
            }
        }

        protected override void OnDestroy()
        {
            try
            {
                RestoreOwnedUniqueFlags(notifyUi: false);
            }
            catch
            {
            }

            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            if (!m_ReconcileRequested)
            {
                Enabled = false;
                return;
            }

            m_ReconcileRequested = false;

            GameManager? gameManager = GameManager.instance;

            if (gameManager == null || !gameManager.gameMode.IsGame())
            {
                Enabled = false;
                return;
            }

            try
            {
                ReconcileNow(
                    m_RequestedAllowMultiple,
                    m_RequestReason);
            }
            catch (System.Exception ex)
            {
                LogUtils.Warn(
                    $"{Mod.ModTag} Unique placement reconcile failed: " +
                    $"{ex.GetType().Name}: {ex.Message}",
                    ex);
            }

            Enabled = false;
        }

        public void ApplyFromOptions(bool allowMultiple)
        {
            const string reason = "Options setting changed";

            if (GameManager.instance?.gameMode.IsGame() != true)
            {
                ScheduleReconcile(allowMultiple, reason);
                return;
            }

            try
            {
                // Options pauses simulation. Apply immediately rather than
                // waiting for the next PrefabUpdate after closing Options.
                CompleteDependency();
                ReconcileNow(allowMultiple, reason);
                m_ReconcileRequested = false;
                Enabled = false;
            }
            catch (System.Exception ex)
            {
                LogUtils.Warn(
                    $"{Mod.ModTag} Live Unique placement update failed: {ex.Message}", ex);
                ScheduleReconcile(allowMultiple, "retry Options setting change");
            }
        }

        public void ScheduleReconcile(bool allowMultiple, string reason)
        {
            m_RequestedAllowMultiple = allowMultiple;
            m_RequestReason = reason ?? string.Empty;

            m_ReconcileRequested = true;
            Enabled = true;
        }

        public void RestoreOwnedChangesForDispose()
        {
            RefreshPlacedUniquePrefabs();
            RestoreOwnedUniqueFlags(notifyUi: true);
        }

        public bool IsKnownUniqueBuilding(Entity prefab)
        {
            if (m_HasLastCheckedBuildingPrefab &&
                prefab == m_LastCheckedBuildingPrefab)
            {
                return m_LastCheckedBuildingIsUnique;
            }

            bool isUnique = ClassifyUniqueBuilding(prefab);
            m_LastCheckedBuildingPrefab = prefab;
            m_LastCheckedBuildingIsUnique = isUnique;
            m_HasLastCheckedBuildingPrefab = true;
            return isUnique;
        }

        private bool ClassifyUniqueBuilding(Entity prefab)
        {
            if (!EntityManager.Exists(prefab) ||
                !EntityManager.HasComponent<BuildingData>(prefab) ||
                !EntityManager.HasComponent<PlaceableObjectData>(prefab))
            {
                return false;
            }

            if (m_KnownUniquePrefabs.Contains(prefab) ||
                m_UniqueRemovedByUs.Contains(prefab))
            {
                return true;
            }

            PlaceableObjectData data =
                EntityManager.GetComponentData<PlaceableObjectData>(prefab);
            return IsUniquePrefab(prefab, data);
        }

        private void ReconcileNow(bool allowMultiple, string reason)
        {
            UniqueModsCompatibility.LogDetectedMods();
            RefreshPlacedUniquePrefabs();

            using NativeArray<Entity> placeablePrefabs =
                m_PlaceablePrefabQuery.ToEntityArray(Allocator.Temp);

            RefreshKnownUniquePrefabs(placeablePrefabs);

            int totalKnownUnique = m_KnownUniquePrefabs.Count;
            int restrictedBefore = CountRestrictedUnique();

            int changedByUs = 0;
            int restoredByUs = 0;

            AnarchyMultipleUniqueState anarchyState =
                AnarchyCompatibility.GetMultipleUniqueState();

            if (allowMultiple)
            {
                foreach (Entity entity in m_KnownUniquePrefabs)
                {
                    if (!EntityManager.Exists(entity) ||
                        !EntityManager.HasComponent<PlaceableObjectData>(entity))
                    {
                        continue;
                    }

                    PlaceableObjectData data =
                        EntityManager.GetComponentData<PlaceableObjectData>(
                            entity);

                    if ((data.m_Flags & PlacementFlags.Unique) == 0)
                        continue;

                    data.m_Flags &= ~PlacementFlags.Unique;
                    EntityManager.SetComponentData(entity, data);

                    m_UniqueRemovedByUs.Add(entity);
                    changedByUs++;

                    NotifyUniqueUi(entity);
                }
            }
            else
            {
                // Recover vanilla uniqueness on canonical UniqueObject prefabs
                // even when our ownership list was reset by a city load.
                restoredByUs = RestoreOwnedUniqueFlags(
                    notifyUi: true, recoverVanillaFlags: true);
            }

            RefreshKnownUniquePrefabs(placeablePrefabs);

            if (!allowMultiple)
            {
                foreach (Entity prefab in m_KnownUniquePrefabs)
                    NotifyUniqueUi(prefab);
            }

            totalKnownUnique = m_KnownUniquePrefabs.Count;
            int restrictedAfter = CountRestrictedUnique();

            UniquePlacementState.SetSnapshot(
                totalKnownUnique,
                restrictedAfter,
                anarchyState,
                UniqueModsCompatibility.GetUiVersion());

#if DEBUG
            LogClassification(placeablePrefabs, allowMultiple, reason);

            int unrestrictedBefore =
                totalKnownUnique - restrictedBefore;

            // Diagnostic detail is Debug-only.
            if (!allowMultiple)
            {
                LogUtils.Info(
                    $"{Mod.ModTag} Unique placement OFF: " +
                    $"Known={totalKnownUnique} | " +
                    $"RestrictedBefore={restrictedBefore} | " +
                    $"Restored={restoredByUs} | " +
                    $"RestrictedAfter={restrictedAfter} | " +
                    $"Anarchy={AnarchyCompatibility.GetLogText(anarchyState)} | " +
                    $"KnownRedundantMods={UniqueModsCompatibility.StatusText}.");
            }

            LogUtils.Info(
                $"{Mod.ModTag} Unique placement reconcile ({reason}): " +
                $"Mod={(allowMultiple ? "ON" : "OFF")} | " +
                $"UniquePlaceables={totalKnownUnique} | " +
                $"RestrictedBefore={restrictedBefore} | " +
                $"AlreadyUnrestricted={unrestrictedBefore} | " +
                $"ChangedByMod={changedByUs} | " +
                $"RestoredByMod={restoredByUs} | " +
                $"RestrictedAfter={restrictedAfter} | " +
                $"OwnedByMod={m_UniqueRemovedByUs.Count} | " +
                $"Anarchy={AnarchyCompatibility.GetLogText(anarchyState)} | " +
                $"RedundantMods={UniqueModsCompatibility.StatusText}.");
#endif
        }

        private void RefreshKnownUniquePrefabs(
            NativeArray<Entity> placeablePrefabs)
        {
            m_HasLastCheckedBuildingPrefab = false;
            m_KnownUniquePrefabs.Clear();

            for (int i = 0; i < placeablePrefabs.Length; i++)
            {
                Entity entity = placeablePrefabs[i];

                if (!EntityManager.Exists(entity) ||
                    !EntityManager.HasComponent<PlaceableObjectData>(entity))
                {
                    continue;
                }

                PlaceableObjectData data =
                    EntityManager.GetComponentData<PlaceableObjectData>(
                        entity);

                if (IsUniquePrefab(entity, data))
                {
                    m_KnownUniquePrefabs.Add(entity);
                }
            }
        }

        private bool IsUniquePrefab(Entity entity, PlaceableObjectData data)
        {
            // 1.7+: SignatureBuilding no longer sets PlacementFlags.Unique or
            // adds Game.Objects.UniqueObject. Only the UniqueObject prefab
            // component does (legacy Signature prefabs get one added by
            // SignatureBuilding.UpgradeLegacyPrefab). SignatureBuildingData
            // alone therefore does not mean vanilla treats a prefab as Unique.
            return (data.m_Flags & PlacementFlags.Unique) != 0 ||
                   m_UniqueRemovedByUs.Contains(entity) ||
                   EntityManager.HasComponent<UniqueObjectData>(entity);
        }

        private int RestoreOwnedUniqueFlags(
            bool notifyUi, bool recoverVanillaFlags = false)
        {
            if (m_UniqueRemovedByUs.Count == 0 && !recoverVanillaFlags)
                return 0;

            // A dedicated Unlimited/Multiple Unique mod is explicitly trying
            // to keep these restrictions removed. Do not fight it.
            if (UniqueModsCompatibility.HasRedundantMods)
            {
                m_UniqueRemovedByUs.Clear();
                return 0;
            }

            List<Entity> remove =
                new(m_UniqueRemovedByUs.Count);

            int restored = 0;

            foreach (Entity entity in m_UniqueRemovedByUs)
            {
                remove.Add(entity);

                if (!EntityManager.Exists(entity) ||
                    !EntityManager.HasComponent<PlaceableObjectData>(entity))
                {
                    continue;
                }

                PlaceableObjectData data =
                    EntityManager.GetComponentData<PlaceableObjectData>(
                        entity);

                if ((data.m_Flags & PlacementFlags.Unique) != 0)
                    continue;

                data.m_Flags |= PlacementFlags.Unique;
                EntityManager.SetComponentData(entity, data);

                restored++;

                if (notifyUi)
                    NotifyUniqueUi(entity);
            }

            for (int i = 0; i < remove.Count; i++)
                m_UniqueRemovedByUs.Remove(remove[i]);

            if (recoverVanillaFlags)
            {
                // 1.7+: decompiled vanilla UniqueObject.Initialize is the only
                // code that sets Unique (SignatureBuilding.Initialize no longer
                // does). UniqueObjectData therefore proves the original vanilla
                // flag, even if our ownership was lost on city load. Do not
                // guess for Signature prefabs without UniqueObject: vanilla
                // allows multiple copies of those.
                foreach (Entity prefab in m_KnownUniquePrefabs)
                {
                    if (!EntityManager.Exists(prefab) ||
                        !EntityManager.HasComponent<PlaceableObjectData>(prefab) ||
                        !EntityManager.HasComponent<UniqueObjectData>(prefab))
                    {
                        continue;
                    }

                    PlaceableObjectData data =
                        EntityManager.GetComponentData<PlaceableObjectData>(prefab);

                    if ((data.m_Flags & PlacementFlags.Unique) != 0)
                        continue;

                    data.m_Flags |= PlacementFlags.Unique;
                    EntityManager.SetComponentData(prefab, data);
                    restored++;

                    if (notifyUi)
                        NotifyUniqueUi(prefab);
                }
            }

            return restored;
        }

        public void RunStatusReport()
        {
            CompleteDependency();
            using NativeArray<Entity> prefabs =
                m_PlaceablePrefabQuery.ToEntityArray(Allocator.Temp);
            LogClassification(prefabs, Mod.Setting?.AllowMultipleUniqueBuildings ?? true,
                "status report");
        }

        // [1.7 Verify] Explicit report or Debug reconcile.
        // Proves which prefabs vanilla 1.7 treats as Unique and that the mod
        // never adds Unique to Signature prefabs without UniqueObject.
        private void LogClassification(
            NativeArray<Entity> placeablePrefabs, bool allowMultiple, string reason)
        {
            int uniqueObjects = 0;
            int uniqueObjectsRestricted = 0;
            int signatures = 0;
            int signaturesWithUniqueObject = 0;
            int signaturesWithoutUniqueObject = 0;
            int signaturesWithoutUniqueObjectRestricted = 0;
            int otherRestricted = 0;
            List<string> nonUniqueSignatures = new();
            PrefabSystem? prefabSystem = World.GetExistingSystemManaged<PrefabSystem>();

            for (int i = 0; i < placeablePrefabs.Length; i++)
            {
                Entity prefab = placeablePrefabs[i];
                if (!EntityManager.Exists(prefab) ||
                    !EntityManager.HasComponent<PlaceableObjectData>(prefab))
                {
                    continue;
                }

                bool restricted =
                    (EntityManager.GetComponentData<PlaceableObjectData>(prefab).m_Flags &
                     PlacementFlags.Unique) != 0;
                bool hasUniqueObject = EntityManager.HasComponent<UniqueObjectData>(prefab);
                bool isSignature = EntityManager.HasComponent<SignatureBuildingData>(prefab);

                if (hasUniqueObject)
                {
                    uniqueObjects++;
                    if (restricted)
                        uniqueObjectsRestricted++;
                }
                else if (restricted && !isSignature)
                {
                    otherRestricted++;
                }

                if (!isSignature)
                    continue;

                signatures++;
                if (hasUniqueObject)
                {
                    signaturesWithUniqueObject++;
                    continue;
                }

                signaturesWithoutUniqueObject++;
                if (restricted)
                    signaturesWithoutUniqueObjectRestricted++;

                if (nonUniqueSignatures.Count < 10)
                {
                    nonUniqueSignatures.Add(
                        prefabSystem != null &&
                        prefabSystem.TryGetPrefab<PrefabBase>(prefab, out PrefabBase p)
                            ? p.name
                            : $"Prefab {prefab.Index}:{prefab.Version}");
                }
            }

            bool redundant = UniqueModsCompatibility.HasRedundantMods;
            int expectedRestricted = allowMultiple ? 0 : uniqueObjects;
            bool uniqueRulePass = redundant || uniqueObjectsRestricted == expectedRestricted;
            bool signatureRulePass = signaturesWithoutUniqueObjectRestricted == 0;

            LogUtils.Info(
                $"{Mod.ModTag} [1.7 Verify] Unique placement ({reason}): " +
                $"{(uniqueRulePass && signatureRulePass ? "ALL PASS" : "CHECK")} | " +
                $"AllowMultiple={(allowMultiple ? "ON" : "OFF")} | " +
                $"UniqueObject prefabs={uniqueObjects}, still limited to 1={uniqueObjectsRestricted} " +
                $"(expected {(redundant ? "n/a: other Unique mod active" : expectedRestricted.ToString())}) | " +
                $"Signature prefabs={signatures}: with UniqueObject={signaturesWithUniqueObject}, " +
                $"without={signaturesWithoutUniqueObject} (vanilla 1.7 allows copies) | " +
                $"Signature without UniqueObject but limited={signaturesWithoutUniqueObjectRestricted} (expected 0) | " +
                $"Other limited prefabs without UniqueObject={otherRestricted}.");

            if (nonUniqueSignatures.Count > 0)
            {
                LogUtils.Info(
                    $"{Mod.ModTag} [1.7 Verify]   Signature prefabs without UniqueObject" +
                    $"{(signaturesWithoutUniqueObject > nonUniqueSignatures.Count ? " (first 10)" : string.Empty)}: " +
                    string.Join(", ", nonUniqueSignatures));
            }
        }

        private int CountRestrictedUnique()
        {
            int count = 0;

            foreach (Entity entity in m_KnownUniquePrefabs)
            {
                if (!EntityManager.Exists(entity) ||
                    !EntityManager.HasComponent<PlaceableObjectData>(entity))
                {
                    continue;
                }

                PlaceableObjectData data =
                    EntityManager.GetComponentData<PlaceableObjectData>(
                        entity);

                if ((data.m_Flags & PlacementFlags.Unique) != 0)
                    count++;
            }

            return count;
        }

        private void RefreshPlacedUniquePrefabs()
        {
            m_PlacedUniquePrefabs.Clear();
            using NativeArray<PrefabRef> placed =
                m_PlacedUniqueQuery.ToComponentDataArray<PrefabRef>(Allocator.Temp);
            foreach (PrefabRef prefab in placed)
                m_PlacedUniquePrefabs.Add(prefab.m_Prefab);
        }

        private void NotifyUniqueUi(Entity prefabEntity)
        {
            try
            {
                UniqueAssetTrackingSystem? trackingSystem =
                    World.GetExistingSystemManaged<UniqueAssetTrackingSystem>();

                if (trackingSystem == null)
                    return;

                // The vanilla hash set removes a prefab when ANY copy is
                // deleted. Use live instances when changing the placement rule.
                bool placed = m_PlacedUniquePrefabs.Contains(prefabEntity);
                NativeParallelHashSet<Entity> tracked = trackingSystem.placedUniqueAssets;
                if (tracked.IsCreated)
                {
                    if (placed)
                        tracked.Add(prefabEntity);
                    else
                        tracked.Remove(prefabEntity);
                }

                trackingSystem.EventUniqueAssetStatusChanged?.Invoke(
                    prefabEntity,
                    placed);
            }
            catch
            {
            }
        }
    }
}
