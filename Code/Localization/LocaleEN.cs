
// <copyright file="LocaleEN.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleEN.cs
// English source of truth.

namespace UniqueBuildings
{
    using System.Collections.Generic;
    using Colossal;

    public sealed class LocaleEN : IDictionarySource
    {
        public const string KeyStatusNoCity = "RealisticSignature.Status.NoCity";
        public const string KeyStatusLoading = "RealisticSignature.Status.Loading";
        public const string KeyStatusLoadCity = "RealisticSignature.Status.LoadCity";
        public const string KeyStatusMultipleAllowed = "RealisticSignature.Status.MultipleAllowed";
        public const string KeyStatusAllowedByAnarchy = "RealisticSignature.Status.ByAnarchy";
        public const string KeyStatusAllowedByAnotherMod = "RealisticSignature.Status.ByAnotherMod";
        public const string KeyStatusOneOfEach = "RealisticSignature.Status.OneOfEach";
        public const string KeyStatusMixedRules = "RealisticSignature.Status.MixedRules";
        public const string KeyStatusSignatureSummaryLine = "RealisticSignature.Status.SignatureSummary";
        public const string KeyStatusCityProvidersLine = "RealisticSignature.Status.CityProviders";
        public const string KeyStatusNone = "RealisticSignature.Status.None";

        // Localized park bonus and verification status values.
        public const string KeyStatusParkBonusNone = "RealisticSignature.Status.ParkBonusNone";
        public const string KeyStatusParkBonusLine = "RealisticSignature.Status.ParkBonusLine";
        public const string KeyStatusCheckNotRun = "RealisticSignature.Status.CheckNotRun";
        public const string KeyStatusCheckPass = "RealisticSignature.Status.CheckPass";
        public const string KeyStatusCheckFail = "RealisticSignature.Status.CheckFail";

        private readonly UniqueBldgSettings m_Setting;

        public LocaleEN(UniqueBldgSettings setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                // Mod title
                { m_Setting.GetSettingsLocaleID(), Mod.ModName },

                // Tabs
                { m_Setting.GetOptionTabLocaleID(UniqueBldgSettings.ActionsTab), "Actions" },
                { m_Setting.GetOptionTabLocaleID(UniqueBldgSettings.StatusTab), "Status" },
                { m_Setting.GetOptionTabLocaleID(UniqueBldgSettings.AboutTab), "About" },

                // Groups
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.BonusGroup), "Signature Bonuses" },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.OtherUniqueGroup),
                    "Other Unique Buildings" },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.UnlockGroup), "Signature Unlocks" },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.PlacementGroup), "Placement" },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.SharedEffectsGroup), "Attractiveness & Nearby Effects" },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.SignatureStatusGroup),
                    "Current City" },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.AboutInfoGroup), "Info" },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.DebugGroup), "Debug / Logging" },

                // Signature Bonuses
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.SignatureBonuses)),
                    "City-wide bonuses"
                },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.SignatureBonuses)),
                    "• <First copy only> **(default)** = one city-wide bonus provider per Unique or Signature type.\n" +
                    "• <No city-wide bonuses> = disable general city-wide bonuses from Unique and Signature buildings. Attractiveness is separate.\n" +
                    "• <Vanilla Stacked Bonuses> = count the bonus from every placed copy.\n" +
                    "Note: <green bonus text> in a building info panel stays visible, even when its bonus is disabled. It's part of the building's description.\n" +
                    "See the **Status** tab for counts, or **About > Status report to log** for actual city modifier values."
                },

                // Per-zone city-wide bonus rules
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.ResidentialSignatureBonuses)),
                    "Residential city-wide" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.ResidentialSignatureBonuses)),
                    "City-wide bonuses from **Residential** Signature buildings. A building's zone decides which rule applies.\n" +
                    "• <First copy only> **(default)** = one city-wide bonus per Signature type.\n" +
                    "• <No city-wide bonuses> = none from Residential Signatures.\n" +
                    "• <Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n" +
                    "Note: <green bonus text> in a building info panel stays visible, even when its bonus is disabled. It's part of the building's description." },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.CommercialSignatureBonuses)),
                    "Commercial city-wide" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.CommercialSignatureBonuses)),
                    "City-wide bonuses from **Commercial** Signature buildings. A building's zone decides which rule applies.\n" +
                    "• <First copy only> **(default)** = one city-wide bonus per Signature type.\n" +
                    "• <No city-wide bonuses> = none from Commercial Signatures.\n" +
                    "• <Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n" +
                    "Note: <green bonus text> in a building info panel stays visible, even when its bonus is disabled. It's part of the building's description." },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.IndustrialSignatureBonuses)),
                    "Industrial city-wide" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.IndustrialSignatureBonuses)),
                    "City-wide bonuses from **Industrial** Signature buildings. Office Signatures have their own rule below.\n" +
                    "• <First copy only> **(default)** = one city-wide bonus per Signature type.\n" +
                    "• <No city-wide bonuses> = none from Industrial Signatures.\n" +
                    "• <Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n" +
                    "Note: <green bonus text> in a building info panel stays visible, even when its bonus is disabled. It's part of the building's description." },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.OfficeSignatureBonuses)),
                    "Office city-wide" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.OfficeSignatureBonuses)),
                    "City-wide bonuses from **Office** Signature buildings. A building's zone decides which rule applies.\n" +
                    "• <First copy only> **(default)** = one city-wide bonus per Signature type.\n" +
                    "• <No city-wide bonuses> = none from Office Signatures.\n" +
                    "• <Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n" +
                    "Note: <green bonus text> in a building info panel stays visible, even when its bonus is disabled. It's part of the building's description." },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.OtherUniqueBonuses)),
                    "Other Unique city-wide" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.OtherUniqueBonuses)),
                    "City-wide bonuses from Unique buildings that are **not** zoned Signatures.\n" +
                    "Includes buildings like city hall, city banks, and unique administration buildings.\n" +
                    "• <First copy only> **(default)** = one city-wide bonus per building type.\n" +
                    "• <No city-wide bonuses> = none from these buildings.\n" +
                    "• <Vanilla Stacked Bonuses> = every placed copy adds its bonus. Extra copies need <Allow multiple copies>.\n" +
                    "Ordinary services that are not Unique buildings are never changed." },

                { m_Setting.GetEnumValueLocaleID(SignatureBonusMode.FirstCopyOnly),
                    "First copy only"
                },
                { m_Setting.GetEnumValueLocaleID(SignatureBonusMode.NoBonuses),
                    "No city-wide bonuses"
                },
                { m_Setting.GetEnumValueLocaleID(SignatureBonusMode.VanillaStacking),
                    "Vanilla Stacked Bonuses"
                },

                // Independent city-wide Attractiveness
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.AttractivenessBonuses)),
                    "Attractiveness city-wide" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.AttractivenessBonuses)),
                    "One rule for city-wide Attractiveness from **all** Unique and Signature buildings, whatever their zone.\n" +
                    "• <First copy only> **(default)** = one city-wide Attractiveness bonus per eligible type.\n" +
                    "• <Vanilla stacking> = every copy contributes its city-wide Attractiveness bonus.\n" +
                    "• <No attractiveness bonus> = city-wide Attractiveness from eligible Unique and Signature buildings is ignored.\n" +
                    "**Attractiveness helps attract tourists.** Each building's own attractiveness is unchanged.\n" +
                    "Note: <green bonus text> in a building info panel stays visible, even when its bonus is disabled. It's part of the building's description." },
                { m_Setting.GetEnumValueLocaleID(SignatureAttractivenessMode.FirstCopyOnly),
                    "First copy only" },
                { m_Setting.GetEnumValueLocaleID(SignatureAttractivenessMode.VanillaStacking),
                    "Vanilla stacking" },
                { m_Setting.GetEnumValueLocaleID(SignatureAttractivenessMode.NoBonuses),
                    "No attractiveness bonus" },

                // Nearby Signature effects
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.NearbySignatureEffects)),
                    "Nearby neighborhood effects"
                },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.NearbySignatureEffects)),
                    "• <Vanilla nearby effects> **(default)** = every eligible Unique or Signature copy keeps nearby effects.\n" +
                    "• <First copy only> = one copy per building type keeps nearby effects.\n" +
                    "• <No nearby effects> = disables their normal nearby effects, not abandoned-building penalties.\n" +
                    "**Building attractiveness** is unchanged."
                },
                { m_Setting.GetEnumValueLocaleID(NearbySignatureMode.Vanilla), "Vanilla nearby effects" },
                { m_Setting.GetEnumValueLocaleID(NearbySignatureMode.FirstCopyOnly), "First copy only" },
                { m_Setting.GetEnumValueLocaleID(NearbySignatureMode.NoEffects), "No nearby effects" },

                // Signature Unlocks
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.UnlockSignatureRequirements)), "Unlock all Signature buildings" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.UnlockSignatureRequirements)),
                    "**ON** = make Signature buildings available without meeting population, zoning, or other progression requirements.\n" +
                    "**OFF** (default) = normal game progression.\n" +
                    "**Important:** This only unlocks <Signature buildings>.\n" +
                    "Other Unique service buildings, " +
                    "such as Police Headquarters or the Central Intelligence Bureau, still require\n" +
                    "<Development points> which you can add/unlock in the game's Progression tree."
                },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.HideBulkUnlockNotifications)), "Hide RSB bulk unlock pop-ups" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.HideBulkUnlockNotifications)),
                    "**ON** (default) = hide pop-ups from RSB's Unlock all Signature buildings.\n" +
                    "- Normal game unlock pop-ups can still appear, e.g. when starting at a higher milestone.\n" +
                    "- Global Signature pop-up suppression takes priority. Your bulk preference is retained."
                },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.HideAllSignaturePopups)), "Hide Signature pop-ups globally" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.HideAllSignaturePopups)),
                    "Hide all Signature building unlock pop-ups (default OFF):\n" +
                    "- Includes RSB, vanilla, DLC and Region Packs, e.g. Iceflake Arena and UK Region Pack buildings.\n" +
                    "- Works with or without Unlock all Signature buildings. No need to enable bulk pop-up suppression.\n" +
                    "- **Not affected:** Milestone and Park level-up pop-ups still appear if enabled in game Options."
                },

                // Multiple Unique
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.AllowMultipleUniqueBuildings)), "Allow multiple copies" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.AllowMultipleUniqueBuildings)),
                    "**ON (default)** = place multiple copies of any building the game marks Unique, including Signatures.\n" +
                    "**OFF** = restore normal one-per-city restrictions where possible. <Anarchy> may also affect placement."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.PreventAutomaticSignatureInfoviews)),
                    "Show buildings clearly when placing" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.PreventAutomaticSignatureInfoviews)),
                    "**ON (default)** = <clear building view> when placing Unique or Signature buildings: " +
                    "no automatic black-out, colored map overlay, or infoview panel popping up.\n" +
                    "**OFF** = restore automatic infoview behavior.\n" +
                    "You can still open the infoview panel manually whenever you want. <Toggle Overlays> takes priority if enabled." },

                // Status
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusPlacementRule)), "Unique placement rule" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusPlacementRule)),
                    "**Multiple copies allowed** = Unique placement restrictions are disabled.\n" +
                    "**One of each** = the usual one-per-city restriction applies.\n" +
                    "<Anarchy> may also allow multiple copies independently.\n" +
                    "**Unlimited copies still active** = the Unique restriction is still OFF. Another mod may affect this, but its source is not confirmed.\n" +
                    "Placement rules do not tell you which city-wide bonuses are active."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusSignatureSummary)), "Signature buildings" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusSignatureSummary)),
                    "**Placed** = total Signature buildings in your city.\n" +
                    "**Types** = different Signature building types.\n" +
                    "<Extra copies> = additional buildings beyond the first of each type.\n" +
                    "Copies without city-wide bonuses are included in this count."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusCityWideEffects)), "Signature city-wide bonuses" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusCityWideEffects)),
                    "**Active / Total** = Signature city-wide providers counted by their group rules / found in the city.\n" +
                    "<Blocked> = providers excluded by their group rules, not the total number of extra buildings.\n" +
                    "**Attractiveness is independent:** a blocked provider may still add Attractiveness if its rule allows it.\n" +
                    "Nearby effects and each building's own attractiveness are separate."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusOtherUniqueBonuses)),
                    "Other Unique city-wide bonuses" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusOtherUniqueBonuses)),
                    "City-wide bonuses from non-Signature Unique buildings, such as City Hall.\n" +
                    "**Active / Total** = providers counted by their group rules / found in the city.\n" +
                    "<Blocked> = providers excluded by the rule. Ordinary non-Unique services are not counted." },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusAttractivenessMode)), "City-wide Attractiveness" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusAttractivenessMode)),
                    "• <First copy only> = one city-wide Attractiveness bonus per eligible Unique or Signature type.\n" +
                    "• <Vanilla stacking> = every copy contributes.\n" +
                    "• <No attractiveness bonus> = eligible Unique and Signature contributions disabled.\n" +
                    "**Shows the selected rule, not a bonus number.**\n" +
                    "For actual city modifier values, use **About > Status report to log**. Green building descriptions stay unchanged." },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusParkDistrictBonus)), "Park district city bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusParkDistrictBonus)),
                    "City-wide bonuses from Park districts (new in 1.7). This mod <does not reduce them>.\n" +
                    "They need a Park district policy that grants the bonus plus matching park buildings in that district:\n" +
                    "**Zoo graduation** = zoos (college/university), **Maintenance** = amusement buildings, " +
                    "**Sickness** = nature reserves, **Tax tolerance** = city parks, **Park pride** = levelled park types.\n" +
                    "Values are vanilla, including the game's caps." },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusBonusCheck)), "City-wide bonus check" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusBonusCheck)),
                    "Result of the last automatic check, comparing the game's own city-wide bonus result with this mod's result.\n" +
                    "**PASS** = only blocked copies lost their bonuses; Park district bonuses and everything else match the game.\n" +
                    "**CHECK** = something differs; send the log.\n" +
                    "The check runs after loading a city, after changing a bonus setting, and after **About > Status report to log**. " +
                    "It needs the game unpaused for a few seconds." },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusRedundantMods)), "Redundant mods detected" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusRedundantMods)),
                    "**None** = no known redundant Unique-placement mod detected.\n" +
                    "<Anarchy> is compatible and is not listed.\n" +
                    "Remove other Unlimited/Multiple Unique mods to avoid overlapping placement behavior."
                },

                // Localized Status values (not translated in log reports)
                { KeyStatusNoCity, "No city loaded yet" },
                { KeyStatusLoading, "Loading…" },
                { KeyStatusLoadCity, "Load a city first to see status" },
                { KeyStatusMultipleAllowed, "Multiple copies allowed" },
                { KeyStatusAllowedByAnarchy, "Multiple allowed by Anarchy" },
                { KeyStatusAllowedByAnotherMod, "Unlimited copies still active" },
                { KeyStatusOneOfEach, "One of each" },
                { KeyStatusMixedRules, "Mixed rules" },
                { KeyStatusSignatureSummaryLine, "{0} placed | {1} types | {2} extra copies" },
                { KeyStatusCityProvidersLine, "{0}/{1} active | {2} blocked" },
                { KeyStatusNone, "None" },
                { KeyStatusParkBonusNone, "{0} Park districts | no city-wide park bonus yet" },
                { KeyStatusParkBonusLine, "{0} Park districts | Park pride {1} | Tax tolerance {2} | Zoo graduation {3}/{4} | Maintenance {5} | Sickness {6}" },
                { KeyStatusCheckNotRun, "Not run yet – unpause the game for a few seconds" },
                { KeyStatusCheckPass, "PASS | {0} | {1}" },
                { KeyStatusCheckFail, "CHECK – see log | {0} | {1}" },

                // About
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.ModNameDisplay)), "Mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.ModNameDisplay)), "Display name of this mod." },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.ModVersionDisplay)), "Version" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.ModVersionDisplay)),
                    "Installed mod version and build type."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.RunStatusReportButton)), "Status report to log" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.RunStatusReportButton)),
                    "Writes current Signature building counts, city-wide bonuses, and nearby effects to the log.\n" +
                    "Does not change any settings or effects.\n" +
                    "Load a city first." },

#if DEBUG
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.RunCompareBonusModesButton)), "Compare bonus modes to log" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.RunCompareBonusModesButton)),
                    "For Debugging:\n" +
                    "Temporarily applies all city-wide bonus and nearby effect modes while the game is paused in Options.\n" +
                    "Reapplies your selected modes when finished.\n" +
                    "Writes results to the mod log.\n" +
                    "Load a city first." },

#endif

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.RunVisitorCapacityReportButton)), "Visitor capacity report to log" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.RunVisitorCapacityReportButton)),
                    "For Debugging:\n" +
                    "Measures how many leisure visitor slots Signature buildings hold, and which of them have a visitor capacity the mod could change.\n" +
                    "Reads only; changes no settings, prefabs or capacities.\n" +
                    "Load a city first." },

#if DEBUG
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.LogVisitorCapacityHourly)), "Sample visitor capacity hourly" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.LogVisitorCapacityHourly)),
                    "For Debugging:\n" +
                    "Writes one short line to the log every in-game hour: venues, seats and visitors present, split into Signature, ordinary and mixed-use.\n" +
                    "Use it for long measurement runs, since visitor numbers rise and fall across the day while the one-off report is a single instant.\n" +
                    "Reads only; changes no settings, prefabs or capacities. Turns itself off when the mod reloads." },
#endif

                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.OpenLogButton)), "Open Log" },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.OpenLogButton)),
                    "Opens this mod's log file. If unavailable, opens the Logs folder."
                },


            };
        }

        public void Unload()
        {
        }
    }
}
