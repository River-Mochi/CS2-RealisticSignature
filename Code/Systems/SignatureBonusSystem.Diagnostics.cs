// <copyright file="SignatureBonusSystem.Diagnostics.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignatureBonusSystem.Diagnostics.cs
// Options entry point and one-click diagnostics of per-category
// city-wide bonus rules.

namespace UniqueBuildings
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Buildings;
    using Game.City;
    using Game.Prefabs;
    using Game.SceneFlow;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;

    public sealed partial class SignatureBonusSystem
    {
        internal void ApplyRulesFromOptions(BonusRules rules, string reason)
        {
            if (GameManager.instance?.gameMode.IsGame() != true)
            {
                ScheduleReconcile(rules, reason);
                return;
            }

            try
            {
                // Options pauses simulation; apply immediately.
                ReconcileNow(rules, reason);
                m_RequestedRules = rules;
                m_ReconcileRequested = false;
                Enabled = false;
            }
            catch (Exception ex)
            {
                LogUtils.Warn($"{Mod.ModTag} Live bonus update failed: {ex.Message}", ex);
                ScheduleReconcile(rules, "Retry " + reason);
            }
        }

        public void RunStatusReport()
        {
            if (GameManager.instance?.gameMode.IsGame() != true)
            {
                LogUtils.Warn($"{Mod.ModTag} Load a city before running the status report.");
                return;
            }

            BonusRules selected = BonusRules.FromSettings();
            StringBuilder report = new();
            report.AppendLine("===== CITY-WIDE STATUS (READ ONLY) =====");
            LogSnapshot(selected, "CURRENT", "Your selected rules", report);
            report.AppendLine($"Report did not change any settings or bonuses.");
            World.GetExistingSystemManaged<SignatureCityModifierFilterSystem>()
                ?.RequestVerification("status report", logReport: true);
            report.AppendLine("A '[1.7 Verify] City-wide modifiers' line follows on the next " +
                "vanilla city-modifier tick (unpause the game for a few seconds).");
            report.AppendLine("===== END CITY-WIDE STATUS =====");
            LogUtils.Info($"{Mod.ModTag} {report.ToString().TrimEnd()}");
        }

#if DEBUG
        public void RunBonusReport()
        {
            if (GameManager.instance?.gameMode.IsGame() != true)
            {
                LogUtils.Warn($"{Mod.ModTag} Load a city before running the bonus report.");
                return;
            }

            BonusRules selected = BonusRules.FromSettings();
            float2[]? selectedModifiers = null;
            StringBuilder report = new();
            report.AppendLine("===== COMPARE CITY-WIDE BONUS MODES =====");
            report.AppendLine($"Selected rules: {selected}");
            report.AppendLine("Tests each mode on ALL categories, then your selected rules, then restores them.");
            report.AppendLine("Attractiveness keeps your selected setting in the first four tests.");
            try
            {
                float2[] vanilla = TestRules(
                    BonusRules.Uniform(SignatureBonusMode.VanillaStacking, selected.Attractiveness),
                    "TEST", "All categories: " + ModeLabel(SignatureBonusMode.VanillaStacking), report);
                float2[] first = TestRules(
                    BonusRules.Uniform(SignatureBonusMode.FirstCopyOnly, selected.Attractiveness),
                    "TEST", "All categories: " + ModeLabel(SignatureBonusMode.FirstCopyOnly), report);
                float2[] none = TestRules(
                    BonusRules.Uniform(SignatureBonusMode.NoBonuses, selected.Attractiveness),
                    "TEST", "All categories: " + ModeLabel(SignatureBonusMode.NoBonuses), report);
                selectedModifiers = TestRules(selected, "TEST", "Your selected rules", report);

                LogDifference("Vanilla vs First copy", vanilla, first, report);
                LogDifference("First copy vs No bonuses", first, none, report);
                LogDifference("Vanilla vs your selected rules", vanilla, selectedModifiers, report);

                report.AppendLine();
                report.AppendLine("===== CITY-WIDE ATTRACTIVENESS MODES =====");
                report.AppendLine("Other city-wide bonuses held at your selected rules.");
                float2[] attrVanilla = TestRules(
                    selected.WithAttractiveness(SignatureAttractivenessMode.VanillaStacking),
                    "TEST ATTR", AttrLabel(SignatureAttractivenessMode.VanillaStacking), report);
                float2[] attrFirst = TestRules(
                    selected.WithAttractiveness(SignatureAttractivenessMode.FirstCopyOnly),
                    "TEST ATTR", AttrLabel(SignatureAttractivenessMode.FirstCopyOnly), report);
                float2[] attrNone = TestRules(
                    selected.WithAttractiveness(SignatureAttractivenessMode.NoBonuses),
                    "TEST ATTR", AttrLabel(SignatureAttractivenessMode.NoBonuses), report);
                LogDifference("Attractiveness Vanilla vs First copy", attrVanilla, attrFirst, report, attractivenessOnly: true);
                LogDifference("Attractiveness First copy vs No bonus", attrFirst, attrNone, report, attractivenessOnly: true);
                report.AppendLine("===== END ATTRACTIVENESS COMPARISON =====");
            }
            catch (Exception ex)
            {
                LogUtils.Warn($"{Mod.ModTag} Bonus report failed: {ex.Message}", ex);
            }
            finally
            {
                try
                {
                    report.AppendLine();
                    ReconcileNow(selected, "bonus report: restore selected rules", logResult: false);
                    float2[] restoredModifiers =
                        LogSnapshot(selected, "RESTORED", "Your selected rules", report);
                    if (selectedModifiers != null)
                    {
                        bool differs = Different(selectedModifiers, restoredModifiers);
                        report.AppendLine($"  Restoration check: " +
                            (differs
                                ? "CHECK - city modifiers differ from selected rules."
                                : "PASS - selected rules and city modifiers restored."));
                        if (differs)
                            LogDifference("Restoration differences", selectedModifiers, restoredModifiers, report);
                    }
                    m_RequestedRules = selected;
                    m_ReconcileRequested = false;
                    Enabled = false;
                }
                catch (Exception ex)
                {
                    LogUtils.Warn($"{Mod.ModTag} Bonus report restore failed: {ex.Message}", ex);
                    ScheduleReconcile(selected, "Restore after report failure");
                }
                report.AppendLine("===== END CITY-WIDE COMPARISON =====");
                LogUtils.Info($"{Mod.ModTag} {report.ToString().TrimEnd()}");
            }
        }

        private float2[] TestRules(BonusRules rules, string phase, string title, StringBuilder report)
        {
            report.AppendLine();
            ReconcileNow(rules, "bonus report test", logResult: false);
            return LogSnapshot(rules, phase, title, report);
        }

#endif

        private sealed class PrefabStats
        {
            public UniqueBonusCategory Category;
            public bool IsSignature;
            public bool NoZone;
            public int Placed;
            public int Providers;
            public int Active;
            public int CityTagged;
            public int AttrTagged;
        }

        private sealed class CategoryStats
        {
            public int Types;
            public int Placed;
            public int Providers;
            public int Active;
            public bool RulePass = true;
            public bool AttrPass = true;
            public int AttrTagged;
        }

        private float2[] LogSnapshot(
            BonusRules rules,
            string phase,
            string title,
            StringBuilder report)
        {
            List<Entity> eligible = GetBonusEligibleBuildings();
            Dictionary<Entity, PrefabStats> byPrefab = new();
            int local = 0;
            int attractivenessProviders = 0;

            foreach (Entity entity in eligible)
            {
                if (!EntityManager.Exists(entity) || !EntityManager.HasComponent<PrefabRef>(entity))
                    continue;

                Entity prefab = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
                if (!byPrefab.TryGetValue(prefab, out PrefabStats? stats))
                {
                    stats = new PrefabStats
                    {
                        Category = GetBonusCategory(entity, prefab),
                        IsSignature = EntityManager.HasComponent<Signature>(entity),
                        NoZone = IsSignatureWithoutZone(entity, prefab),
                    };
                    byPrefab.Add(prefab, stats);
                }

                stats.Placed++;
                bool cityTag = EntityManager.HasComponent<SignatureBonusSuppressed>(entity);
                if (cityTag)
                    stats.CityTagged++;
                if (EntityManager.HasComponent<SignatureAttractivenessSuppressed>(entity))
                    stats.AttrTagged++;

                if (stats.IsSignature)
                {
                    if (EntityManager.HasComponent<LocalEffectProvider>(entity)) local++;
                    if (EntityManager.HasComponent<AttractivenessProvider>(entity)) attractivenessProviders++;
                }

                if (!EntityManager.HasComponent<CityEffectProvider>(entity))
                    continue;

                stats.Providers++;
                if (!cityTag)
                    stats.Active++;
            }

            Dictionary<UniqueBonusCategory, CategoryStats> byCategory = new();
            foreach (UniqueBonusCategory category in BonusRules.AllCategories)
                byCategory[category] = new CategoryStats();

            bool independent = AttractivenessIndependent;
            int noZoneTypes = 0;
            foreach (PrefabStats stats in byPrefab.Values)
            {
                CategoryStats c = byCategory[stats.Category];
                c.Types++;
                c.Placed += stats.Placed;
                c.Providers += stats.Providers;
                c.Active += stats.Active;
                c.AttrTagged += stats.AttrTagged;
                if (stats.NoZone)
                    noZoneTypes++;

                if (stats.CityTagged != ExpectedTagged(rules.CityMode(stats.Category), stats.Placed))
                    c.RulePass = false;

                int expectedAttr = independent
                    ? ExpectedTagged(rules.AttractivenessMode(stats.Category), stats.Placed)
                    : 0;
                if (stats.AttrTagged != expectedAttr)
                    c.AttrPass = false;
            }

            bool allPass = true;
            bool attrPass = true;
            report.AppendLine($"  {phase}: {title}");
            foreach (UniqueBonusCategory category in BonusRules.AllCategories)
            {
                CategoryStats c = byCategory[category];
                allPass &= c.RulePass;
                attrPass &= c.AttrPass;

                string label = CategoryLabel(category);
                string mode = ModeLabel(rules.CityMode(category));
                if (c.Placed == 0)
                {
                    report.AppendLine($"    {label}: {mode} | none placed");
                    continue;
                }

                report.AppendLine($"    {label}: {mode} | " +
                    $"{c.Placed} placed, {c.Types} types, {c.Placed - c.Types} extra | " +
                    $"city-wide providers {c.Active}/{c.Providers} active | " +
                    $"Rule check: {(c.RulePass ? "PASS" : "CHECK")}");
            }

            report.AppendLine($"    City-wide Attractiveness: {AttrLabel(rules.Attractiveness)} | " +
                $"Rule check: {(attrPass ? "PASS" : "CHECK")} " +
                (independent ? "(own tags)" : "(uses city-wide tags)"));
            report.AppendLine($"    Rule check (all categories): {(allPass && attrPass ? "PASS" : "CHECK")}");

            if (noZoneTypes > 0)
            {
                report.AppendLine($"    Signature types without zone data (counted as Other Unique): {noZoneTypes}");
            }

            if (phase == "CURRENT")
            {
                report.AppendLine($"    Signature nearby providers: {local} | " +
                    $"Building attractiveness providers (untouched): {attractivenessProviders}");

                // Show duplicates once, not again for every test.
                PrefabSystem? prefabs = World.GetExistingSystemManaged<PrefabSystem>();
                foreach (KeyValuePair<Entity, PrefabStats> pair in byPrefab)
                {
                    PrefabStats stats = pair.Value;
                    if (stats.Placed < 2)
                        continue;

                    string name = $"Prefab {pair.Key.Index}:{pair.Key.Version}";
                    if (prefabs != null &&
                        prefabs.TryGetPrefab<PrefabBase>(pair.Key, out PrefabBase prefab))
                    {
                        name = prefab.name;
                    }

                    report.AppendLine($"    Duplicate {name} [{CategoryLabel(stats.Category)}]: " +
                        $"{stats.Placed} placed | {stats.Active}/{stats.Providers} city-wide providers active");
                }
            }

            EntityQuery cityQuery = GetEntityQuery(ComponentType.ReadOnly<City>());
            using NativeArray<Entity> cities = cityQuery.ToEntityArray(Allocator.Temp);
            if (cities.Length != 1 || !EntityManager.HasBuffer<CityModifier>(cities[0]))
            {
                LogUtils.Warn($"{Mod.ModTag} [{phase}] No city modifier buffer available.");
                return Array.Empty<float2>();
            }

            DynamicBuffer<CityModifier> buffer =
                EntityManager.GetBuffer<CityModifier>(cities[0], isReadOnly: true);
            float2[] result = new float2[buffer.Length];
            for (int i = 0; i < buffer.Length; i++)
                result[i] = buffer[i].m_Delta;

            int attractivenessIndex = (int)CityModifierType.Attractiveness;
            float2 cityAttractiveness =
                attractivenessIndex < result.Length
                    ? result[attractivenessIndex]
                    : default;

            // Real CityModifier values: absolute (x) and relative (y).
            // Other buildings and city policies may also contribute here.
            report.AppendLine(
                $"    ACTUAL city Attractiveness modifier: " +
                $"absolute={cityAttractiveness.x:0.####} | " +
                $"relative={cityAttractiveness.y * 100f:0.####}% " +
                "(whole city, including other sources)");

            return result;
        }

        private static int ExpectedTagged(SignatureBonusMode mode, int placed)
        {
            return mode switch
            {
                SignatureBonusMode.VanillaStacking => 0,
                SignatureBonusMode.NoBonuses => placed,
                _ => Math.Max(0, placed - 1),
            };
        }

        private static string CategoryLabel(UniqueBonusCategory category)
        {
            return category switch
            {
                UniqueBonusCategory.Residential => "Residential Signature",
                UniqueBonusCategory.Commercial => "Commercial Signature",
                UniqueBonusCategory.Industrial => "Industrial Signature",
                UniqueBonusCategory.Office => "Office Signature",
                _ => "Other Unique",
            };
        }

        private static string ModeLabel(SignatureBonusMode mode)
        {
            return mode switch
            {
                SignatureBonusMode.VanillaStacking => "Vanilla stacking",
                SignatureBonusMode.FirstCopyOnly => "First copy only",
                SignatureBonusMode.NoBonuses => "No city-wide bonuses",
                _ => mode.ToString(),
            };
        }

        private static string AttrLabel(SignatureAttractivenessMode mode)
        {
            return mode switch
            {
                SignatureAttractivenessMode.FollowCityWide => "First copy only (retired option)",
                SignatureAttractivenessMode.VanillaStacking => "Vanilla stacking",
                SignatureAttractivenessMode.FirstCopyOnly => "First copy only",
                SignatureAttractivenessMode.NoBonuses => "No attractiveness bonus",
                _ => mode.ToString(),
            };
        }

#if DEBUG
        private static void LogDifference(string label, float2[] before, float2[] after,
            StringBuilder report, bool attractivenessOnly = false)
        {
            int changed = 0;
            int unexpected = 0;
            StringBuilder names = new();
            StringBuilder values = new();
            int size = Math.Max(before.Length, after.Length);
            for (int i = 0; i < size; i++)
            {
                float2 a = i < before.Length ? before[i] : default;
                float2 b = i < after.Length ? after[i] : default;
                bool differs = SignatureCityModifierFilterSystem.Differs(a, b);
                bool nonFinite = !math.all(math.isfinite(a)) || !math.all(math.isfinite(b));
                if (differs)
                {
                    if (changed < 8)
                    {
                        if (names.Length > 0)
                            names.Append(", ");
                        names.Append((CityModifierType)i);
                    }
                    changed++;
                    if (attractivenessOnly && (i != (int)CityModifierType.Attractiveness || nonFinite))
                        unexpected++;
                }

                // Always show LoanInterest during Attractiveness comparisons,
                // even when identical or within floating-point tolerance.
                if (differs || (attractivenessOnly && i == (int)CityModifierType.LoanInterest))
                {
                    values.AppendLine($"    {(CityModifierType)i}: " +
                        $"abs {a.x:R} -> {b.x:R} (delta {b.x - a.x:R}); " +
                        $"rel {a.y:R} -> {b.y:R} (delta {b.y - a.y:R})" +
                        (nonFinite ? " [NON-FINITE]" : differs ? "" : " [within tolerance]"));
                }
            }

            string suffix = changed > 8 ? ", ..." : string.Empty;
            report.AppendLine($"  {label}: {changed} changed city modifier types" +
                (names.Length == 0 ? "." : $" ({names}{suffix})."));
            report.Append(values);
            if (attractivenessOnly)
                report.AppendLine($"    Unrelated modifier check: " +
                    (unexpected == 0 ? "PASS" : $"CHECK ({unexpected} unexpected or non-finite)"));
        }

        private static bool Different(float2[] a, float2[] b)
        {
            int length = Math.Max(a.Length, b.Length);
            for (int i = 0; i < length; i++)
            {
                float2 x = i < a.Length ? a[i] : default;
                float2 y = i < b.Length ? b[i] : default;
                if (SignatureCityModifierFilterSystem.Differs(x, y))
                    return true;
            }
            return false;
        }
#endif
    }
}
