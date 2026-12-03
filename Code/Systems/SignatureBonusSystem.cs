// <copyright file="SignatureBonusSystem.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignatureBonusSystem.cs
// Tags city-wide bonus providers per category rule (Signature by zone,
// Other Unique), independently from nearby and building attractiveness.

namespace UniqueBuildings
{
    using System.Collections.Generic;
    using Colossal.Serialization.Entities;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Buildings;
    using Game.Common;
    using Game.Prefabs;
    using Game.SceneFlow;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;

    /// <summary>
    /// Runtime-only BUB marker for Signature buildings whose city-wide
    /// bonus must be ignored.
    ///
    /// Deliberately not serializable. Vanilla CityEffectProvider remains
    /// untouched so removing BUB restores normal game behavior.
    /// </summary>
    internal struct SignatureBonusSuppressed :
        IComponentData,
        IQueryTypeParameter
    {
    }

    // Runtime only. This does not modify prefab data or saved game data.
    internal struct SignatureAttractivenessSuppressed : IComponentData, IQueryTypeParameter
    {
    }

    public sealed partial class SignatureBonusSystem : GameSystemBase
    {
        private readonly Dictionary<Entity, Entity> m_FirstCopyByPrefab =
            new();

        private readonly Dictionary<Entity, UniqueBonusCategory> m_CategoryByPrefab =
            new();

        private EntityQuery m_SignatureQuery;
        private EntityQuery m_OtherUniqueCityProviderQuery;
        private EntityQuery m_SuppressedQuery;
        private EntityQuery m_AttractivenessSuppressedQuery;

        private bool m_ReconcileRequested;
        private BonusRules m_RequestedRules;
        private string m_RequestReason = string.Empty;

        /// <summary>
        /// True when Attractiveness uses its own suppression tags (set during
        /// reconcile). Read by SignatureCityModifierFilterSystem.
        /// </summary>
        internal static bool AttractivenessIndependent { get; private set; }

        protected override void OnCreate()
        {
            base.OnCreate();

            m_SignatureQuery = GetEntityQuery(
                new EntityQueryDesc
                {
                    All = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Signature>(),
                        ComponentType.ReadOnly<PrefabRef>(),
                    },
                    None = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Deleted>(),
                        ComponentType.ReadOnly<Destroyed>(),
                        ComponentType.ReadOnly<Temp>(),
                    },
                });

            // Non-Signature Unique service buildings can also have CityEffects.
            // Include only actual city providers, and verify that their prefabs
            // were originally Unique before placement restrictions were removed.
            m_OtherUniqueCityProviderQuery = GetEntityQuery(
                new EntityQueryDesc
                {
                    All = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Building>(),
                        ComponentType.ReadOnly<CityEffectProvider>(),
                        ComponentType.ReadOnly<PrefabRef>(),
                    },
                    None = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Signature>(),
                        ComponentType.ReadOnly<Deleted>(),
                        ComponentType.ReadOnly<Destroyed>(),
                        ComponentType.ReadOnly<Temp>(),
                    },
                });

            m_SuppressedQuery = GetEntityQuery(
                ComponentType.ReadOnly<SignatureBonusSuppressed>());
            m_AttractivenessSuppressedQuery = GetEntityQuery(
                ComponentType.ReadOnly<SignatureAttractivenessSuppressed>());

            m_RequestedRules = BonusRules.FromSettings();
            Enabled = false;
        }

        protected override void OnGameLoaded(
            Context serializationContext)
        {
            base.OnGameLoaded(serializationContext);

            m_FirstCopyByPrefab.Clear();
            m_CategoryByPrefab.Clear();

            ScheduleReconcile(BonusRules.FromSettings(), "city load");
        }

        protected override void OnDestroy()
        {
            try
            {
                RestoreOwnedChangesForDispose(
                    logResult: false);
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

            if (gameManager == null ||
                !gameManager.gameMode.IsGame())
            {
                Enabled = false;
                return;
            }

            try
            {
                ReconcileNow(m_RequestedRules, m_RequestReason);
            }
            catch (System.Exception ex)
            {
                LogUtils.WarnOnce("bonus-reconcile", () =>
                    $"{Mod.ModTag} Signature bonus reconcile failed: " +
                    $"{ex.GetType().Name}: {ex.Message}",
                    ex);
            }

            Enabled = false;
        }

        public void ScheduleReconcile(string reason)
        {
            ScheduleReconcile(BonusRules.FromSettings(), reason);
        }

        internal void ScheduleReconcile(
            BonusRules rules,
            string reason)
        {
            m_RequestedRules = rules;
            m_RequestReason = reason ?? string.Empty;

            m_ReconcileRequested = true;
            Enabled = true;
        }

        public void RestoreOwnedChangesForDispose()
        {
            RestoreOwnedChangesForDispose(
                logResult: true);
        }

        /// <summary>
        /// Bonus category of a placed building. Signature buildings use their
        /// zone (vanilla SpawnableBuildingData.m_ZonePrefab -> ZoneData).
        /// Signature prefabs without zone data fall back to OtherUnique.
        /// </summary>
        internal UniqueBonusCategory GetBonusCategory(Entity building, Entity prefab)
        {
            if (!EntityManager.HasComponent<Signature>(building))
                return UniqueBonusCategory.OtherUnique;

            if (m_CategoryByPrefab.TryGetValue(prefab, out UniqueBonusCategory cached))
                return cached;

            UniqueBonusCategory category = UniqueBonusCategory.OtherUnique;
            if (EntityManager.HasComponent<SpawnableBuildingData>(prefab))
            {
                Entity zonePrefab =
                    EntityManager.GetComponentData<SpawnableBuildingData>(prefab).m_ZonePrefab;

                if (zonePrefab != Entity.Null &&
                    EntityManager.HasComponent<ZoneData>(zonePrefab))
                {
                    ZoneData zone = EntityManager.GetComponentData<ZoneData>(zonePrefab);
                    category = zone.m_AreaType switch
                    {
                        Game.Zones.AreaType.Residential => UniqueBonusCategory.Residential,
                        Game.Zones.AreaType.Commercial => UniqueBonusCategory.Commercial,
                        Game.Zones.AreaType.Industrial => zone.IsOffice()
                            ? UniqueBonusCategory.Office
                            : UniqueBonusCategory.Industrial,
                        _ => UniqueBonusCategory.OtherUnique,
                    };
                }
            }

            // Do not cache an unresolved zone: asset data may arrive later.
            if (category != UniqueBonusCategory.OtherUnique)
                m_CategoryByPrefab[prefab] = category;
            return category;
        }

        /// <summary>True for a Signature building whose zone is unknown.</summary>
        internal bool IsSignatureWithoutZone(Entity building, Entity prefab)
        {
            return EntityManager.HasComponent<Signature>(building) &&
                   GetBonusCategory(building, prefab) == UniqueBonusCategory.OtherUnique;
        }

        private void ReconcileNow(
            BonusRules rules,
            string reason,
            bool logResult = true)
        {
            CompleteDependency();

            List<Entity> buildings = GetBonusEligibleBuildings();

            Dictionary<Entity, List<Entity>> copiesByPrefab =
                BuildCopiesByPrefab(buildings);

            PruneFirstCopyMap(copiesByPrefab);
            SelectFirstCopies(copiesByPrefab);

            int changed =
                ApplyTags<SignatureBonusSuppressed>(rules, copiesByPrefab, attractiveness: false);

            // When every category uses the same Attractiveness rule as its
            // city-wide rule, reuse SignatureBonusSuppressed tags.
            bool independent = rules.AttractivenessIndependent;
            int attractivenessChanged = independent
                ? ApplyTags<SignatureAttractivenessSuppressed>(rules, copiesByPrefab, attractiveness: true)
                : RemoveAllTags<SignatureAttractivenessSuppressed>(m_AttractivenessSuppressedQuery);
            AttractivenessIndependent = independent;

            HashSet<Entity> eligible = new(buildings);
            changed += RemoveStaleTags<SignatureBonusSuppressed>(m_SuppressedQuery, eligible);
            attractivenessChanged +=
                RemoveStaleTags<SignatureAttractivenessSuppressed>(m_AttractivenessSuppressedQuery, eligible);

            RefreshCityWideEffects();

            // Automatic verification is for a city load or an explicit rule
            // change, not for every building update or diagnostic test.
            if (logResult && (reason == "city load" || reason.EndsWith("setting changed", System.StringComparison.Ordinal)))
                World.GetExistingSystemManaged<SignatureCityModifierFilterSystem>()
                    ?.RequestVerification(reason == "city load" ? reason : "rule applied");

            SignatureScanState.Clear();

#if DEBUG
            if (logResult)
            {
                LogUtils.Info(
                    $"{Mod.ModTag} City-wide bonus reconcile ({reason}): " +
                    $"Rules: {rules} | " +
                    $"BonusEligibleBuildings={buildings.Count} | " +
                    $"Types={copiesByPrefab.Count} | " +
                    $"Suppressed={CountTagged<SignatureBonusSuppressed>(buildings)} | " +
                    $"Changed={changed} | AttrIndependent={independent} | " +
                    $"AttrTagged={CountTagged<SignatureAttractivenessSuppressed>(buildings)} | " +
                    $"AttrChanged={attractivenessChanged}.");
            }
#endif
        }

        private List<Entity> GetNonSignatureUniqueCityProviders()
        {
            List<Entity> result = new();
            UniquePlacementSystem? placement =
                World.GetExistingSystemManaged<UniquePlacementSystem>();

            if (placement == null)
                return result;

            using NativeArray<Entity> candidates =
                m_OtherUniqueCityProviderQuery.ToEntityArray(Allocator.Temp);

            foreach (Entity entity in candidates)
            {
                Entity prefab = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
                if (placement.IsKnownUniqueBuilding(prefab))
                    result.Add(entity);
            }

            return result;
        }

        private List<Entity> GetBonusEligibleBuildings()
        {
            using NativeArray<Entity> signatures =
                m_SignatureQuery.ToEntityArray(Allocator.Temp);

            List<Entity> result = new(signatures.Length + 16);
            foreach (Entity entity in signatures)
                result.Add(entity);

            result.AddRange(GetNonSignatureUniqueCityProviders());
            return result;
        }

        private Dictionary<Entity, List<Entity>>
            BuildCopiesByPrefab(
                List<Entity> buildings)
        {
            Dictionary<Entity, List<Entity>> result =
                new();

            for (int i = 0; i < buildings.Count; i++)
            {
                Entity entity = buildings[i];

                if (!EntityManager.Exists(entity) ||
                    !EntityManager.HasComponent<PrefabRef>(
                        entity))
                {
                    continue;
                }

                Entity prefab =
                    EntityManager
                        .GetComponentData<PrefabRef>(
                            entity)
                        .m_Prefab;

                if (!result.TryGetValue(
                        prefab,
                        out List<Entity>? copies))
                {
                    copies = new List<Entity>();

                    result.Add(
                        prefab,
                        copies);
                }

                copies.Add(entity);
            }

            return result;
        }

        private void PruneFirstCopyMap(
            Dictionary<Entity, List<Entity>>
                copiesByPrefab)
        {
            if (m_FirstCopyByPrefab.Count == 0)
                return;

            List<Entity> stalePrefabs = new();

            foreach (
                KeyValuePair<Entity, Entity> pair
                in m_FirstCopyByPrefab)
            {
                if (!copiesByPrefab.TryGetValue(
                        pair.Key,
                        out List<Entity>? copies) ||
                    !copies.Contains(pair.Value))
                {
                    stalePrefabs.Add(pair.Key);
                }
            }

            for (int i = 0;
                 i < stalePrefabs.Count;
                 i++)
            {
                m_FirstCopyByPrefab.Remove(
                    stalePrefabs[i]);
            }
        }

        private void SelectFirstCopies(
            Dictionary<Entity, List<Entity>>
                copiesByPrefab)
        {
            foreach (
                KeyValuePair<Entity, List<Entity>> pair
                in copiesByPrefab)
            {
                if (m_FirstCopyByPrefab.TryGetValue(
                        pair.Key,
                        out Entity existingWinner) &&
                    pair.Value.Contains(existingWinner))
                {
                    continue;
                }

                if (pair.Value.Count == 0)
                    continue;

                Entity winner = pair.Value[0];

                for (int i = 1;
                     i < pair.Value.Count;
                     i++)
                {
                    Entity candidate = pair.Value[i];

                    if (ComesBefore(
                            candidate,
                            winner))
                    {
                        winner = candidate;
                    }
                }

                m_FirstCopyByPrefab[pair.Key] =
                    winner;
            }
        }

        /// <summary>
        /// Adds/removes tag T on every copy according to its category rule.
        /// </summary>
        private int ApplyTags<T>(
            BonusRules rules,
            Dictionary<Entity, List<Entity>> copiesByPrefab,
            bool attractiveness)
        {
            int changed = 0;

            foreach (KeyValuePair<Entity, List<Entity>> pair in copiesByPrefab)
            {
                if (pair.Value.Count == 0)
                    continue;

                UniqueBonusCategory category = GetBonusCategory(pair.Value[0], pair.Key);
                SignatureBonusMode mode = attractiveness
                    ? rules.AttractivenessMode(category)
                    : rules.CityMode(category);

                m_FirstCopyByPrefab.TryGetValue(pair.Key, out Entity winner);

                foreach (Entity entity in pair.Value)
                {
                    bool shouldSuppress = BonusRules.ShouldSuppress(mode, entity == winner);
                    bool suppressed = EntityManager.HasComponent<T>(entity);
                    if (shouldSuppress == suppressed)
                        continue;

                    if (shouldSuppress)
                        EntityManager.AddComponent<T>(entity);
                    else
                        EntityManager.RemoveComponent<T>(entity);

                    changed++;
                }
            }

            return changed;
        }

        private int RemoveAllTags<T>(EntityQuery query)
        {
            using NativeArray<Entity> tagged = query.ToEntityArray(Allocator.Temp);
            int changed = 0;
            foreach (Entity entity in tagged)
            {
                if (!EntityManager.Exists(entity) || !EntityManager.HasComponent<T>(entity))
                    continue;

                EntityManager.RemoveComponent<T>(entity);
                changed++;
            }

            return changed;
        }

        // Tags left on buildings that are no longer eligible (e.g. a service
        // building that stopped being a city-wide provider).
        private int RemoveStaleTags<T>(EntityQuery query, HashSet<Entity> eligible)
        {
            using NativeArray<Entity> tagged = query.ToEntityArray(Allocator.Temp);
            int changed = 0;
            foreach (Entity entity in tagged)
            {
                if (eligible.Contains(entity) ||
                    !EntityManager.Exists(entity) ||
                    !EntityManager.HasComponent<T>(entity))
                {
                    continue;
                }

                EntityManager.RemoveComponent<T>(entity);
                changed++;
            }

            return changed;
        }

        internal int CountRuleMismatches(BonusRules rules)
        {
            CompleteDependency();
            List<Entity> buildings = GetBonusEligibleBuildings();
            Dictionary<Entity, List<Entity>> copiesByPrefab = BuildCopiesByPrefab(buildings);
            HashSet<Entity> eligible = new(buildings);
            int mismatches = AttractivenessIndependent == rules.AttractivenessIndependent ? 0 : 1;

            foreach (KeyValuePair<Entity, List<Entity>> pair in copiesByPrefab)
            {
                UniqueBonusCategory category = GetBonusCategory(pair.Value[0], pair.Key);
                bool hasWinner = m_FirstCopyByPrefab.TryGetValue(pair.Key, out Entity winner) &&
                    pair.Value.Contains(winner);
                if (!hasWinner && (rules.CityMode(category) == SignatureBonusMode.FirstCopyOnly ||
                    rules.AttractivenessMode(category) == SignatureBonusMode.FirstCopyOnly))
                    mismatches++;

                foreach (Entity entity in pair.Value)
                {
                    bool city = BonusRules.ShouldSuppress(rules.CityMode(category), entity == winner);
                    bool attr = rules.AttractivenessIndependent &&
                        BonusRules.ShouldSuppress(rules.AttractivenessMode(category), entity == winner);
                    if (EntityManager.HasComponent<SignatureBonusSuppressed>(entity) != city)
                        mismatches++;
                    if (EntityManager.HasComponent<SignatureAttractivenessSuppressed>(entity) != attr)
                        mismatches++;
                }
            }

            using NativeArray<Entity> cityTags = m_SuppressedQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in cityTags)
                if (!eligible.Contains(entity))
                    mismatches++;

            using NativeArray<Entity> attrTags = m_AttractivenessSuppressedQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in attrTags)
                if (!eligible.Contains(entity))
                    mismatches++;

            return mismatches;
        }

        private int CountTagged<T>(List<Entity> buildings)
        {
            int count = 0;
            foreach (Entity entity in buildings)
            {
                if (EntityManager.Exists(entity) && EntityManager.HasComponent<T>(entity))
                    count++;
            }

            return count;
        }

        private void RefreshCityWideEffects()
        {
            SignatureCityModifierFilterSystem?
                filterSystem =
                    World.GetExistingSystemManaged<
                        SignatureCityModifierFilterSystem>();

            filterSystem?.RefreshNow();

            // Verification is requested separately by city load, Options,
            // or the explicit report button.
        }

        private void RestoreOwnedChangesForDispose(
            bool logResult)
        {
            CompleteDependency();

            int changed = RemoveAllTags<SignatureBonusSuppressed>(m_SuppressedQuery);
            int attractivenessChanged =
                RemoveAllTags<SignatureAttractivenessSuppressed>(m_AttractivenessSuppressedQuery);
            AttractivenessIndependent = false;

            RefreshCityWideEffects();

            m_FirstCopyByPrefab.Clear();

            SignatureScanState.Clear();

#if DEBUG
            if (logResult)
            {
                LogUtils.Info(
                    $"{Mod.ModTag} Restored vanilla city-wide " +
                    $"Signature bonuses: " +
                    $"RemovedSuppressionTags={changed} | RemovedAttrTags={attractivenessChanged}.");
            }
#endif
        }

        private static bool ComesBefore(
            Entity candidate,
            Entity current)
        {
            if (candidate.Index != current.Index)
            {
                return candidate.Index <
                       current.Index;
            }

            return candidate.Version <
                   current.Version;
        }
    }
}
