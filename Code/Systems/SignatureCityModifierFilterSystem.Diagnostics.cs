// <copyright file="SignatureCityModifierFilterSystem.Diagnostics.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignatureCityModifierFilterSystem.Diagnostics.cs
// [1.7 Verify] log: compares the real vanilla CityModifier result (captured
// right after CityModifierUpdateSystem) with the mod's filtered result.
// Read only: any scratch rebuild is restored before returning.

namespace UniqueBuildings
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Colossal.Serialization.Entities;
    using CS2Shared.RiverMochi;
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

    public sealed partial class SignatureCityModifierFilterSystem
    {
        private const float kVerifyTolerance = 0.0001f;

        private EntityQuery m_AllProviderQuery;
        private bool m_VerifyRequested;
        private string m_VerifyReason = string.Empty;
        private string m_LastVerifyKey = string.Empty;

        /// <summary>
        /// Logs one [1.7 Verify] report on the next vanilla city-modifier
        /// tick (every 256 simulation frames; needs the game unpaused).
        /// </summary>
        public void RequestVerification(string reason)
        {
            m_VerifyRequested = true;
            m_VerifyReason = reason ?? string.Empty;
        }

        protected override void OnGameLoaded(Context serializationContext)
        {
            base.OnGameLoaded(serializationContext);
            m_LastVerifyKey = string.Empty;
            SignatureScanState.ClearVerifyResult();
            RequestVerification("city load");
        }

        /// <summary>
        /// Current Park (leisure) district city bonus, computed with the same
        /// inputs vanilla CityModifierUpdateSystem uses. For the Status panel.
        /// </summary>
        public bool TryGetParkBonus(
            out CityModifierUpdateSystem.LeisureCityBonus bonus,
            out int parkDistricts)
        {
            bonus = default;
            parkDistricts = 0;

            if (m_CityQuery.CalculateEntityCount() != 1)
                return false;

            CompleteDependency();
            bonus = GetLeisureCityBonus(m_CityQuery.GetSingletonEntity());
            parkDistricts = m_LeisureDistrictQuery.CalculateEntityCount();
            return true;
        }

        private void CreateVerificationQueries()
        {
            // Same provider set vanilla CityModifierUpdateSystem uses.
            m_AllProviderQuery = GetEntityQuery(
                ComponentType.ReadOnly<CityEffectProvider>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Destroyed>(),
                ComponentType.Exclude<Temp>());
        }

        private bool ShouldVerifyThisPass()
        {
#if DEBUG
            // Debug builds check every vanilla tick but only log on change.
            return true;
#else
            return m_VerifyRequested;
#endif
        }

        private float2[]? TryCaptureVanillaModifiers()
        {
            try
            {
                if (m_CityQuery.CalculateEntityCount() != 1)
                    return null;

                Entity city = m_CityQuery.GetSingletonEntity();
                if (!EntityManager.HasBuffer<CityModifier>(city))
                    return null;

                // GetBuffer completes vanilla's job that wrote this buffer.
                return ToDeltas(EntityManager.GetBuffer<CityModifier>(city, isReadOnly: true));
            }
            catch (Exception ex)
            {
                LogUtils.Warn($"{Mod.ModTag} [1.7 Verify] capture failed: {ex.Message}", ex);
                return null;
            }
        }

        private void LogVerification(float2[] vanilla, bool modRebuilt)
        {
            bool forced = m_VerifyRequested;
            string reason = forced ? m_VerifyReason : "periodic (debug)";
            m_VerifyRequested = false;

            if (m_CityQuery.CalculateEntityCount() != 1)
                return;

            CompleteDependency();
            Entity city = m_CityQuery.GetSingletonEntity();
            if (!EntityManager.HasBuffer<CityModifier>(city) ||
                !EntityManager.HasBuffer<Policy>(city))
            {
                return;
            }

            m_RefreshData.Update(this);
            CityModifierUpdateSystem.LeisureCityBonus leisure = GetLeisureCityBonus(city);
            int leisureDistricts = m_LeisureDistrictQuery.CalculateEntityCount();

            DynamicBuffer<CityModifier> modifiers = EntityManager.GetBuffer<CityModifier>(city);
            DynamicBuffer<Policy> policies = EntityManager.GetBuffer<Policy>(city, isReadOnly: true);
            CityModifier[] finalRaw = modifiers.AsNativeArray().ToArray();
            float2[] final = ToDeltas(modifiers);

            // What vanilla should produce: every provider + leisure bonus.
            float2[] expected = RebuildScratch(modifiers, policies, finalRaw, leisure);
            // What passing default would produce (pre-fix behaviour).
            float2[] withoutLeisure = RebuildScratch(modifiers, policies, finalRaw, default);

            List<int> parityDiff = DiffTypes(vanilla, expected);
            List<int> leisureTypes = DiffTypes(expected, withoutLeisure);
            List<int> modChanges = DiffTypes(vanilla, final);
            HashSet<int> allowed = GetSuppressedProviderTypes();

            List<int> unexpected = new();
            foreach (int type in modChanges)
            {
                if (!allowed.Contains(type))
                    unexpected.Add(type);
            }

            bool leisureKept = true;
            foreach (int type in leisureTypes)
            {
                if (!allowed.Contains(type) && Differs(Get(vanilla, type), Get(final, type)))
                    leisureKept = false;
            }

            SignatureBonusMode cityMode =
                Mod.Setting?.SignatureBonuses ?? SignatureBonusMode.FirstCopyOnly;
            SignatureBonusMode attrMode =
                SignatureBonusSystem.GetEffectiveAttractivenessMode(cityMode);
            int citySuppressed = m_SuppressedCityProviderQuery.CalculateEntityCount();
            int attrSuppressed = m_AttractivenessSuppressedProviderQuery.CalculateEntityCount();

            bool parityPass = parityDiff.Count == 0;
            bool changesPass = unexpected.Count == 0;
            bool expectNoChange = citySuppressed == 0 && attrSuppressed == 0;
            bool noChangePass = !expectNoChange || modChanges.Count == 0;

            // Keep the Status row current even when the log line is skipped.
            // Periodic debug passes keep the last requested reason.
            SignatureScanState.SetVerifyResult(
                parityPass && changesPass && leisureKept && noChangePass,
                forced || !SignatureScanState.HasVerifyResult
                    ? reason
                    : SignatureScanState.VerifyReason);

            string key = $"{parityPass}|{changesPass}|{leisureKept}|{noChangePass}|" +
                $"{cityMode}|{attrMode}|{citySuppressed}|{attrSuppressed}|" +
                $"{Names(modChanges)}|{Names(leisureTypes)}";
            if (!forced && key == m_LastVerifyKey)
                return;
            m_LastVerifyKey = key;

            uint frame = World.GetExistingSystemManaged<SimulationSystem>()?.frameIndex ?? 0;
            bool allPass = parityPass && changesPass && leisureKept && noChangePass;

            StringBuilder r = new();
            r.AppendLine($"[1.7 Verify] City-wide modifiers ({reason}, frame {frame}): " +
                (allPass ? "ALL PASS" : "CHECK"));
            r.AppendLine($"  Rules: City-wide={cityMode} | Attractiveness={attrMode} | " +
                $"Suppressed providers: city-wide={citySuppressed}, attractiveness-only={attrSuppressed} | " +
                $"Mod rebuilt this tick={(modRebuilt ? "yes" : "no (vanilla result kept)")}");
            r.AppendLine($"  Leisure districts={leisureDistricts} | LeisureCityBonus: " +
                $"ZooGraduation=({leisure.m_ZooGraduation.x:0.###}, {leisure.m_ZooGraduation.y:0.###}) " +
                $"ParkPride={leisure.m_ParkPride:0.###} " +
                $"Maintenance={leisure.m_MaintenanceEfficiency * 100f:0.##}% " +
                $"Sickness={leisure.m_SicknessChance * 100f:0.##}% " +
                $"TaxTolerance={leisure.m_TaxTolerance:0.###}");
            r.AppendLine($"  Leisure bonus feeds: {(leisureTypes.Count == 0 ? "nothing yet (no active leisure bonus)" : Names(leisureTypes))}" +
                (leisureTypes.Count == 0 ? string.Empty : "  <- would be lost if the bonus were not passed"));
            r.AppendLine($"  [A] Parity: mod rebuild of ALL providers + leisure == vanilla game output: " +
                (parityPass ? "PASS" : $"CHECK ({parityDiff.Count} types differ)"));
            AppendValues(r, parityDiff, vanilla, expected, "vanilla", "modAll");
            r.AppendLine($"  [B] Leisure-bonus types unchanged by the mod: {(leisureKept ? "PASS" : "CHECK")}");
            r.AppendLine($"  [C] Every change vs vanilla comes from a suppressed provider's own modifier types: " +
                (changesPass ? "PASS" : $"CHECK (unexpected: {Names(unexpected)})"));
            if (expectNoChange)
            {
                r.AppendLine($"  [D] Nothing suppressed, so no changes expected: " +
                    (noChangePass ? "PASS" : "CHECK"));
            }

            r.AppendLine($"  Mod changes vs vanilla: {(modChanges.Count == 0 ? "none" : modChanges.Count + " types")}");
            AppendValues(r, modChanges, vanilla, final, "vanilla", "mod");
            LogUtils.Info($"{Mod.ModTag} {r.ToString().TrimEnd()}");
        }

        private float2[] RebuildScratch(
            DynamicBuffer<CityModifier> modifiers,
            DynamicBuffer<Policy> policies,
            CityModifier[] restore,
            CityModifierUpdateSystem.LeisureCityBonus leisure)
        {
            NativeList<ArchetypeChunk> chunks =
                m_AllProviderQuery.ToArchetypeChunkListAsync(Allocator.TempJob, out JobHandle job);
            try
            {
                job.Complete();
                using NativeList<CityModifierData> temp = new(10, Allocator.Temp);
                m_RefreshData.RefreshCityModifiers(modifiers, policies, chunks, temp, in leisure);
                return ToDeltas(modifiers);
            }
            finally
            {
                chunks.Dispose();
                modifiers.ResizeUninitialized(restore.Length);
                for (int i = 0; i < restore.Length; i++)
                    modifiers[i] = restore[i];
            }
        }

        private HashSet<int> GetSuppressedProviderTypes()
        {
            HashSet<int> result = new();
            AddProviderTypes(m_SuppressedCityProviderQuery, result, attractivenessOnly: false);
            AddProviderTypes(m_AttractivenessSuppressedProviderQuery, result, attractivenessOnly: true);
            return result;
        }

        private void AddProviderTypes(EntityQuery query, HashSet<int> result, bool attractivenessOnly)
        {
            using NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in entities)
            {
                if (!EntityManager.HasComponent<PrefabRef>(entity))
                    continue;

                AddPrefabTypes(EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab,
                    result, attractivenessOnly);

                if (!EntityManager.HasBuffer<InstalledUpgrade>(entity))
                    continue;

                DynamicBuffer<InstalledUpgrade> upgrades =
                    EntityManager.GetBuffer<InstalledUpgrade>(entity, isReadOnly: true);
                for (int i = 0; i < upgrades.Length; i++)
                {
                    Entity upgrade = upgrades[i].m_Upgrade;
                    if (EntityManager.Exists(upgrade) && EntityManager.HasComponent<PrefabRef>(upgrade))
                    {
                        AddPrefabTypes(EntityManager.GetComponentData<PrefabRef>(upgrade).m_Prefab,
                            result, attractivenessOnly);
                    }
                }
            }
        }

        private void AddPrefabTypes(Entity prefab, HashSet<int> result, bool attractivenessOnly)
        {
            if (!EntityManager.HasBuffer<CityModifierData>(prefab))
                return;

            DynamicBuffer<CityModifierData> data =
                EntityManager.GetBuffer<CityModifierData>(prefab, isReadOnly: true);
            for (int i = 0; i < data.Length; i++)
            {
                if (!attractivenessOnly || data[i].m_Type == CityModifierType.Attractiveness)
                    result.Add((int)data[i].m_Type);
            }
        }

        private static float2[] ToDeltas(DynamicBuffer<CityModifier> buffer)
        {
            float2[] result = new float2[buffer.Length];
            for (int i = 0; i < buffer.Length; i++)
                result[i] = buffer[i].m_Delta;
            return result;
        }

        private static float2 Get(float2[] values, int index) =>
            index < values.Length ? values[index] : default;

        private static bool Differs(float2 a, float2 b)
        {
            float tolX = kVerifyTolerance * math.max(1f, math.abs(a.x));
            float tolY = kVerifyTolerance * math.max(1f, math.abs(a.y));
            return math.abs(a.x - b.x) > tolX || math.abs(a.y - b.y) > tolY;
        }

        private static List<int> DiffTypes(float2[] a, float2[] b)
        {
            List<int> result = new();
            int length = Math.Max(a.Length, b.Length);
            for (int i = 0; i < length; i++)
            {
                if (Differs(Get(a, i), Get(b, i)))
                    result.Add(i);
            }
            return result;
        }

        private static string Names(List<int> types)
        {
            if (types.Count == 0)
                return "-";

            StringBuilder sb = new();
            foreach (int type in types)
            {
                if (sb.Length > 0)
                    sb.Append(", ");
                sb.Append((CityModifierType)type);
            }
            return sb.ToString();
        }

        private static void AppendValues(
            StringBuilder r, List<int> types, float2[] a, float2[] b,
            string labelA, string labelB)
        {
            for (int i = 0; i < types.Count && i < 16; i++)
            {
                int type = types[i];
                float2 x = Get(a, type);
                float2 y = Get(b, type);
                r.AppendLine($"      {(CityModifierType)type}: " +
                    $"{labelA}(abs={x.x:0.####}, rel={x.y * 100f:0.##}%) -> " +
                    $"{labelB}(abs={y.x:0.####}, rel={y.y * 100f:0.##}%)");
            }

            if (types.Count > 16)
                r.AppendLine($"      ... {types.Count - 16} more");
        }
    }
}
