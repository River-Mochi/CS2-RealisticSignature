// <copyright file="SignaturePopupSuppressionSystem.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignaturePopupSuppressionSystem.cs
// Suppress Signature notifications only. Never remove Unlock events or
// change the game's shared popup setting.

namespace UniqueBuildings
{
    using System;
    using System.Collections.Generic;
    using Colossal.Serialization.Entities;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Prefabs;
    using Game.SceneFlow;
    using Game.UI.InGame;
    using Unity.Collections;
    using Unity.Entities;

    public sealed partial class SignaturePopupSuppressionSystem : GameSystemBase
    {
        private const int kMaxBatchLogs = 3;
        private EntityQuery m_UnlockQuery;
        private SignatureBuildingUISystem m_SignatureUi = null!;
        private readonly HashSet<Entity> m_SeenPrefabs = new();
        private bool m_WasSuppressing;
        private bool m_CityLoadPending;
        private int m_BatchLogs;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_UnlockQuery = GetEntityQuery(ComponentType.ReadOnly<Unlock>());
            m_SignatureUi = World.GetOrCreateSystemManaged<SignatureBuildingUISystem>();
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);
            m_SeenPrefabs.Clear();
            m_WasSuppressing = false;
            m_BatchLogs = 0;
            m_CityLoadPending = mode.IsGame();
            Enabled = mode.IsGame();
        }

        protected override void OnUpdate()
        {
            try
            {
                UniqueBldgSettings? settings = Mod.Setting;
                if (settings == null || GameManager.instance?.gameMode.IsGame() != true)
                    return;

                if (m_CityLoadPending)
                {
                    m_CityLoadPending = false;
                    LogUtils.Info(
                        $"{Mod.ModTag} City load: SettingsVersion={settings.SettingsVersion} | " +
                        $"Unlock={settings.UnlockSignatureRequirements} | " +
                        $"HideBulkPopups={settings.HideBulkUnlockNotifications} | " +
                        $"HideAllSignaturePopups={settings.HideAllSignaturePopups}.");
                }

                if (!settings.HideAllSignaturePopups)
                {
                    m_WasSuppressing = false;
                    return;
                }

                // Clear an already queued list once when enabling the option.
                // Vanilla publishes the empty list on an update without
                // Signature unlock events. Do not suppress that update.
                if (!m_WasSuppressing)
                {
                    m_SignatureUi.ClearUnlockedSignature();
                    m_WasSuppressing = true;
                }

                if (m_UnlockQuery.IsEmptyIgnoreFilter)
                    return;

                // Same criteria as vanilla SignatureBuildingUISystem.OnUpdate.
                // Leave the events intact for toolbar, achievements, etc.
                using NativeArray<Unlock> unlocks =
                    m_UnlockQuery.ToComponentDataArray<Unlock>(Allocator.Temp);
                bool hasSignatureUnlock = false;
                int newCandidates = 0;

                foreach (Unlock unlocked in unlocks)
                {
                    Entity prefab = unlocked.m_Prefab;
                    if (!EntityManager.HasComponent<SignatureBuildingData>(prefab) ||
                        !EntityManager.HasComponent<UIObjectData>(prefab))
                        continue;

                    hasSignatureUnlock = true;
                    if (m_SeenPrefabs.Add(prefab))
                        newCandidates++;
                }

                if (!hasSignatureUnlock)
                    return;

                // Public vanilla method also used by UnlockAllSystem.
                // Run immediately before the Signature UI, not after publication.
                m_SignatureUi.SkipUpdate();

                if (newCandidates > 0 && m_BatchLogs < kMaxBatchLogs)
                {
                    m_BatchLogs++;
                    LogUtils.Info(
                        $"{Mod.ModTag} Signature popup filter: skipped UI update | " +
                        $"NewCandidatePrefabs={newCandidates} | " +
                        $"DistinctCandidatesThisCity={m_SeenPrefabs.Count}.");
                }
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce("signature-popup-filter", () =>
                    $"{Mod.ModTag} Signature popup filter failed: {ex.Message}", ex);
            }
        }

        public void RunStatusReport()
        {
            LogUtils.Info(
                $"{Mod.ModTag} Signature popup status: " +
                $"HideAll={Mod.Setting?.HideAllSignaturePopups ?? false} | " +
                $"DistinctVanillaUnlockCandidatesThisCity={m_SeenPrefabs.Count} | " +
                $"BatchLogs={m_BatchLogs}/{kMaxBatchLogs}. " +
                "Milestone and park UI untouched.");
        }
    }
}
