// <copyright file="SignatureCityModifierFilterSystem.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignatureCityModifierFilterSystem.cs
// Rebuilds derived city modifiers while excluding suppressed Signature
// providers, with optional independent city-wide Attractiveness filtering.
// 1.7+: also re-applies vanilla's leisure-district city bonuses (zoo
// graduation, park pride, maintenance, sickness, tax tolerance), which
// RefreshCityModifiers now adds on top of policy/building modifiers.

namespace UniqueBuildings
{
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Areas;
    using Game.Buildings;
    using Game.City;
    using Game.Common;
    using Game.Policies;
    using Game.Prefabs;
    using Game.Simulation;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Jobs;
    using Unity.Mathematics;

    public sealed partial class SignatureCityModifierFilterSystem :
        GameSystemBase
    {
        private EntityQuery m_EffectProviderQuery;
        private EntityQuery m_SuppressedCityProviderQuery;
        private EntityQuery m_AttractivenessProviderQuery;
        private EntityQuery m_AttractivenessSuppressedProviderQuery;
        private EntityQuery m_CityQuery;
        private EntityQuery m_UpdatedCityQuery;
        private EntityQuery m_LeisureDistrictQuery;
        private EntityQuery m_LeisureConfigQuery;

        private ComponentLookup<LeisureDistrict> m_LeisureDistrictData;
        private BufferLookup<DistrictModifier> m_DistrictModifiers;

        private UpdateSystem m_UpdateSystem = null!;

        private CityModifierUpdateSystem.CityModifierRefreshData
            m_RefreshData;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_UpdateSystem =
                World.GetOrCreateSystemManaged<UpdateSystem>();

            m_EffectProviderQuery = GetEntityQuery(
                new EntityQueryDesc
                {
                    All = new ComponentType[]
                    {
                        ComponentType.ReadOnly<
                            CityEffectProvider>(),
                    },
                    None = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Deleted>(),
                        ComponentType.ReadOnly<Destroyed>(),
                        ComponentType.ReadOnly<Temp>(),
                        ComponentType.ReadOnly<
                            SignatureBonusSuppressed>(),
                    },
                });

            // No suppressed city provider means the vanilla modifier result
            // is already correct. Skip redundant city-wide rebuild.
            m_SuppressedCityProviderQuery = GetEntityQuery(
                new EntityQueryDesc
                {
                    All = new ComponentType[]
                    {
                        ComponentType.ReadOnly<CityEffectProvider>(),
                        ComponentType.ReadOnly<SignatureBonusSuppressed>(),
                    },
                    None = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Deleted>(),
                        ComponentType.ReadOnly<Destroyed>(),
                        ComponentType.ReadOnly<Temp>(),
                    },
                });

            m_AttractivenessProviderQuery = GetEntityQuery(
                new EntityQueryDesc
                {
                    All = new ComponentType[] { ComponentType.ReadOnly<CityEffectProvider>() },
                    None = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Deleted>(),
                        ComponentType.ReadOnly<Destroyed>(),
                        ComponentType.ReadOnly<Temp>(),
                        ComponentType.ReadOnly<SignatureAttractivenessSuppressed>(),
                    },
                });
            m_AttractivenessSuppressedProviderQuery = GetEntityQuery(
                new EntityQueryDesc
                {
                    All = new ComponentType[]
                    {
                        ComponentType.ReadOnly<CityEffectProvider>(),
                        ComponentType.ReadOnly<SignatureAttractivenessSuppressed>(),
                    },
                    None = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Deleted>(),
                        ComponentType.ReadOnly<Destroyed>(),
                        ComponentType.ReadOnly<Temp>(),
                    },
                });

            m_CityQuery = GetEntityQuery(
                ComponentType.ReadOnly<Game.City.City>());

            // Used only after ModificationBarrier4 so city policy changes are handled immediately
            // w/out watching our own CityModifier writes.
            m_UpdatedCityQuery = GetEntityQuery(
                ComponentType.ReadOnly<Game.City.City>(),
                ComponentType.ReadOnly<Updated>());

            // Same inputs vanilla CityModifierUpdateSystem uses to build
            // LeisureCityBonus, so our rebuild keeps leisure district bonuses.
            m_LeisureDistrictQuery = GetEntityQuery(
                ComponentType.ReadOnly<LeisureDistrict>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Temp>());

            m_LeisureConfigQuery = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<LeisureConfigData>()
                .WithOptions(EntityQueryOptions.IncludeSystems)
                .Build(this);

            m_LeisureDistrictData =
                GetComponentLookup<LeisureDistrict>(isReadOnly: true);
            m_DistrictModifiers =
                GetBufferLookup<DistrictModifier>(isReadOnly: true);

            CreateVerificationQueries();

            m_RefreshData =
                new CityModifierUpdateSystem
                    .CityModifierRefreshData(this);
        }

        public override int GetUpdateInterval(
            SystemUpdatePhase phase)
        {
            // Match vanilla CityModifierUpdateSystem exactly.
            if (phase == SystemUpdatePhase.GameSimulation)
                return 256;

            return 1;
        }

        protected override void OnUpdate()
        {
            bool simulationPass =
                m_UpdateSystem.currentPhase == SystemUpdatePhase.GameSimulation;

            // In GameSimulation this system has the same 256-tick interval as
            // vanilla CityModifierUpdateSystem and runs immediately after it,
            // so the buffer still holds the real vanilla result here.
            float2[]? vanillaModifiers =
                simulationPass && ShouldVerifyThisPass()
                    ? TryCaptureVanillaModifiers()
                    : null;

            bool hasSuppression =
                !m_SuppressedCityProviderQuery.IsEmptyIgnoreFilter ||
                !m_AttractivenessSuppressedProviderQuery.IsEmptyIgnoreFilter;

            // No suppressed provider means the vanilla result is already correct.
            // In Modification4 only correct a rebuild when the city was updated.
            bool rebuild = hasSuppression &&
                (simulationPass ||
                 m_UpdateSystem.currentPhase != SystemUpdatePhase.Modification4 ||
                 !m_UpdatedCityQuery.IsEmptyIgnoreFilter);

            bool rebuildSucceeded = true;
            if (rebuild)
            {
                try
                {
                    rebuildSucceeded = RefreshNow();
                }
                catch (System.Exception ex)
                {
                    rebuildSucceeded = false;
                    SignatureScanState.SetVerifyResult(false, "rebuild failed");
                    LogUtils.WarnOnce("city-bonus-filter", () =>
                        $"{Mod.ModTag} City-wide Signature bonus " +
                        $"filter failed: " +
                        $"{ex.GetType().Name}: {ex.Message}",
                        ex);
                }
            }

            if (vanillaModifiers == null)
                return;

            try
            {
                LogVerification(vanillaModifiers, rebuild, rebuildSucceeded);
            }
            catch (System.Exception ex)
            {
                SignatureScanState.SetVerifyResult(false, "verification failed");
                LogUtils.WarnOnce("city-bonus-check", () =>
                    $"{Mod.ModTag} [1.7 Verify] city-wide check failed: " +
                    $"{ex.GetType().Name}: {ex.Message}",
                    ex);
            }
        }

        public bool RefreshNow()
        {
            if (m_CityQuery.CalculateEntityCount() != 1)
                return false;

            CompleteDependency();

            Entity cityEntity =
                m_CityQuery.GetSingletonEntity();

            if (!EntityManager.HasBuffer<CityModifier>(
                    cityEntity) ||
                !EntityManager.HasBuffer<Policy>(
                    cityEntity))
            {
                return false;
            }

            // Set by SignatureBonusSystem when any category uses a different
            // Attractiveness rule than its city-wide rule.
            bool attractivenessIndependent =
                SignatureBonusSystem.AttractivenessIndependent;

            m_RefreshData.Update(this);

            CityModifierUpdateSystem.LeisureCityBonus leisureBonus =
                GetLeisureCityBonus(cityEntity);

            NativeList<ArchetypeChunk>
                effectProviderChunks =
                    m_EffectProviderQuery
                        .ToArchetypeChunkListAsync(
                            Allocator.TempJob,
                            out JobHandle chunkJob);

            try
            {
                chunkJob.Complete();
                DynamicBuffer<CityModifier> modifiers =
                    EntityManager.GetBuffer<CityModifier>(
                        cityEntity);

                DynamicBuffer<Policy> policies =
                    EntityManager.GetBuffer<Policy>(
                        cityEntity,
                        isReadOnly: true);

                using NativeList<CityModifierData>
                    tempModifierList =
                        new(10, Allocator.Temp);

                // Vanilla clears this buffer before rebuilding it. Keep the
                // previous result so a failed pass never leaves partial bonuses.
                using NativeArray<CityModifier> previous =
                    new(modifiers.AsNativeArray(), Allocator.Temp);
                try
                {
                    m_RefreshData.RefreshCityModifiers(
                        modifiers,
                        policies,
                        effectProviderChunks,
                        tempModifierList,
                        in leisureBonus);

                    if (attractivenessIndependent)
                    {
                        ReplaceAttractivenessModifier(
                            modifiers, policies, in leisureBonus);
                    }
                }
                catch
                {
                    modifiers.ResizeUninitialized(previous.Length);
                    for (int i = 0; i < previous.Length; i++)
                        modifiers[i] = previous[i];

                    SignatureScanState.SetVerifyResult(false, "rebuild failed; previous modifiers restored");
                    LogUtils.WarnOnce("city-bonus-rollback", () =>
                        $"{Mod.ModTag} City modifier rebuild failed; previous modifier buffer restored.");
                    throw;
                }
            }
            finally
            {
                effectProviderChunks.Dispose();
            }

            return true;
        }

        private CityModifierUpdateSystem.LeisureCityBonus
            GetLeisureCityBonus(Entity cityEntity)
        {
            m_LeisureDistrictData.Update(this);
            m_DistrictModifiers.Update(this);

            // Vanilla uses default config if the singleton is missing.
            m_LeisureConfigQuery.TryGetSingleton(
                out LeisureConfigData leisureConfig);

            DynamicBuffer<LeisureTypeLevel> leisureTypeLevels =
                EntityManager.HasBuffer<LeisureTypeLevel>(cityEntity)
                    ? EntityManager.GetBuffer<LeisureTypeLevel>(
                        cityEntity, isReadOnly: true)
                    : default;

            using NativeArray<Entity> leisureDistricts =
                m_LeisureDistrictQuery.ToEntityArray(Allocator.Temp);

            return CityModifierUpdateSystem.GetLeisureCityBonus(
                leisureDistricts,
                m_LeisureDistrictData,
                m_DistrictModifiers,
                in leisureConfig,
                leisureTypeLevels);
        }

        private void ReplaceAttractivenessModifier(
            DynamicBuffer<CityModifier> modifiers,
            DynamicBuffer<Policy> policies,
            in CityModifierUpdateSystem.LeisureCityBonus leisureBonus)
        {
            // NativeArray's indexer mutates the struct, so this must not be
            // a readonly "using" local (CS1654). Dispose in finally instead.
            NativeArray<CityModifier> original =
                new(modifiers.Length, Allocator.Temp);
            try
            {
                for (int i = 0; i < original.Length; i++)
                    original[i] = modifiers[i];

                NativeList<ArchetypeChunk> chunks =
                    m_AttractivenessProviderQuery.ToArchetypeChunkListAsync(
                        Allocator.TempJob, out JobHandle job);

                CityModifier attractiveness = default;
                int index = (int)CityModifierType.Attractiveness;
                bool found = false;
                try
                {
                    job.Complete();
                    using NativeList<CityModifierData> temp =
                        new(10, Allocator.Temp);
                    // Leisure bonuses never touch Attractiveness; pass the
                    // same value so this pass matches the main rebuild.
                    m_RefreshData.RefreshCityModifiers(
                        modifiers, policies, chunks, temp, in leisureBonus);
                    found = index < modifiers.Length;
                    if (found)
                        attractiveness = modifiers[index];
                }
                finally
                {
                    // Keep other city modifiers even if the second pass fails.
                    modifiers.ResizeUninitialized(original.Length);
                    for (int i = 0; i < original.Length; i++)
                        modifiers[i] = original[i];
                    chunks.Dispose();
                }

                if (found && index >= modifiers.Length)
                {
                    int oldLength = modifiers.Length;
                    modifiers.ResizeUninitialized(index + 1);
                    for (int i = oldLength; i < modifiers.Length; i++)
                        modifiers[i] = default;
                }

                if (index < modifiers.Length)
                    modifiers[index] = attractiveness;
            }
            finally
            {
                original.Dispose();
            }
        }
    }
}
