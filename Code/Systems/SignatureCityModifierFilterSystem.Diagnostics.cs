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
        private bool m_LogVerificationRequested;
        private string m_VerifyReason = string.Empty;
        private string m_LastVerifyKey = string.Empty;

        /// <summary>
        /// Logs one [1.7 Verify] report on the next vanilla city-modifier
        /// tick (every 256 simulation frames; needs the game unpaused).
        /// </summary>
        public void RequestVerification(string reason, bool logReport = false)
        {
            m_VerifyRequested = true;
            // A later automatic request must not cancel an explicit report.
            if (!m_LogVerificationRequested || logReport)
                m_VerifyReason = reason ?? string.Empty;
            m_LogVerificationRequested |= logReport;
            SignatureScanState.ClearVerifyResult();
        }

        protected override void OnGameLoaded(Context serializationContext)
        {
            base.OnGameLoaded(serializationContext);
            m_LastVerifyKey = string.Empty;
            m_LogVerificationRequested = false;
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
                SignatureScanState.SetVerifyResult(false, "capture failed");
                LogUtils.WarnOnce("city-bonus-capture", () => $"{Mod.ModTag} [1.7 Verify] capture failed: {ex.Message}", ex);
                return null;
            }
        }

        private void LogVerification(float2[] vanilla, bool modRebuilt, bool rebuildSucceeded)
        {
            bool requested = m_VerifyRequested;
            bool logReport = m_LogVerificationRequested;
            string reason = requested ? m_VerifyReason : "periodic (debug)";
            m_VerifyRequested = false;
            m_LogVerificationRequested = false;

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
            float2[] expected = RebuildScratch(m_AllProviderQuery, modifiers, policies, finalRaw, leisure);
            // What passing default would produce (pre-fix behaviour).
            float2[] withoutLeisure = RebuildScratch(m_AllProviderQuery, modifiers, policies, finalRaw, default);

            // Independently rebuild the exact selected provider set, including
            // leisure in both passes. A change merely having an allowed type is
            // not enough: every modifier must equal the expected filtered value.
            float2[] filtered = RebuildScratch(
                m_EffectProviderQuery, modifiers, policies, finalRaw, leisure);
            if (SignatureBonusSystem.AttractivenessIndependent)
            {
                float2[] attraction = RebuildScratch(
                    m_AttractivenessProviderQuery, modifiers, policies, finalRaw, leisure);
                int index = (int)CityModifierType.Attractiveness;
                if (index >= filtered.Length && index < attraction.Length)
                    Array.Resize(ref filtered, index + 1);
                if (index < filtered.Length)
                    filtered[index] = Get(attraction, index);
            }
            List<int> filteredDiff = DiffTypes(filtered, final);
            SignatureBonusSystem? bonusSystem =
                World.GetExistingSystemManaged<SignatureBonusSystem>();
            int tagMismatches = bonusSystem?.CountRuleMismatches(BonusRules.FromSettings()) ?? -1;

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

            // The filtered rebuild includes the original leisure contribution
            // even for modifier types also supplied by suppressed buildings.
            bool leisureKept = filteredDiff.Count == 0;

            string rules = BonusRules.FromSettings().ToString();
            bool attrIndependent = SignatureBonusSystem.AttractivenessIndependent;
            int citySuppressed = m_SuppressedCityProviderQuery.CalculateEntityCount();
            int attrSuppressed = m_AttractivenessSuppressedProviderQuery.CalculateEntityCount();

            bool parityPass = parityDiff.Count == 0;
            bool changesPass = unexpected.Count == 0;
            bool expectNoChange = citySuppressed == 0 && attrSuppressed == 0;
            bool noChangePass = !expectNoChange || modChanges.Count == 0;

            bool allPass = rebuildSucceeded && tagMismatches == 0 &&
                parityPass && changesPass && leisureKept && noChangePass;

            SignatureScanState.SetVerifyResult(
                allPass,
                requested || !SignatureScanState.HasVerifyResult
                    ? reason
                    : SignatureScanState.VerifyReason);

            string key = $"{allPass}|{parityPass}|{changesPass}|{leisureKept}|{noChangePass}|" +
                $"{rules}|{attrIndependent}|{citySuppressed}|{attrSuppressed}|" +
                $"{tagMismatches}|{Names(filteredDiff)}|{Names(modChanges)}|{Names(leisureTypes)}";
#if !DEBUG
            // Keep Status live, but successful automatic checks never write
            // to the public Release log. Only requested reports and failures do.
            if (!logReport && allPass)
                return;
#else
            if (!requested && !logReport && key == m_LastVerifyKey)
                return;
#endif
            m_LastVerifyKey = key;
            uint frame = World.GetExistingSystemManaged<SimulationSystem>()?.frameIndex ?? 0;

            StringBuilder r = new();
            r.AppendLine($"[1.7 Verify] City-wide modifiers ({reason}, frame {frame}): " +
                (allPass ? "ALL PASS" : "CHECK"));
            r.AppendLine($"  Rules: {rules} | AttractivenessIndependent={attrIndependent}");
            r.AppendLine($"  " +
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
            r.AppendLine($"  [B] Exact filtered modifiers (including leisure): " +
                (leisureKept ? "PASS" : $"CHECK ({filteredDiff.Count} types differ)"));
            AppendValues(r, filteredDiff, filtered, final, "expected", "actual");
            r.AppendLine($"  [Rules] Provider tags match each category and attractiveness: " +
                (tagMismatches == 0 ? "PASS" : $"CHECK ({tagMismatches} mismatches)"));
            r.AppendLine($"  [Rebuild] {(rebuildSucceeded ? "PASS" : "CHECK - rebuild failed")}");
            r.AppendLine($"  [C] Every change vs vanilla comes from a suppressed provider's own modifier types: " +
                (changesPass ? "PASS" : $"CHECK (unexpected: {Names(unexpected)})"));
            if (expectNoChange)
            {
                r.AppendLine($"  [D] Nothing suppressed, so no changes expected: " +
                    (noChangePass ? "PASS" : "CHECK"));
            }

            r.AppendLine($"  Mod changes vs vanilla: {(modChanges.Count == 0 ? "none" : modChanges.Count + " types")}");
            AppendValues(r, modChanges, vanilla, final, "vanilla", "mod");
            if (logReport)
                LogUtils.Info($"{Mod.ModTag} {r.ToString().TrimEnd()}");
#if DEBUG
            else
                LogUtils.Info($"{Mod.ModTag} {r.ToString().TrimEnd()}");
#else
            else
                LogUtils.WarnOnce("city-bonus-verification", () => $"{Mod.ModTag} {r.ToString().TrimEnd()}");
#endif
        }

        private float2[] RebuildScratch(
            EntityQuery providerQuery,
            DynamicBuffer<CityModifier> modifiers,
            DynamicBuffer<Policy> policies,
            CityModifier[] restore,
            CityModifierUpdateSystem.LeisureCityBonus leisure)
        {
            NativeList<ArchetypeChunk> chunks =
                providerQuery.ToArchetypeChunkListAsync(Allocator.TempJob, out JobHandle job);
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

        internal static bool Differs(float2 a, float2 b)
        {
            if (!math.all(math.isfinite(a)) || !math.all(math.isfinite(b)))
                return true;

            // Preserve the existing verification tolerance; make it symmetric
            // and use the same comparison in manual reports.
            float tolX = kVerifyTolerance * math.max(1f, math.max(math.abs(a.x), math.abs(b.x)));
            float tolY = kVerifyTolerance * math.max(1f, math.max(math.abs(a.y), math.abs(b.y)));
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
                    $"{labelA}(abs={x.x:R}, rel={x.y:R}) -> " +
                    $"{labelB}(abs={y.x:R}, rel={y.y:R}); " +
                    $"delta(abs={y.x - x.x:R}, rel={y.y - x.y:R})");
            }

            if (types.Count > 16)
                r.AppendLine($"      ... {types.Count - 16} more");
        }
    }
}
