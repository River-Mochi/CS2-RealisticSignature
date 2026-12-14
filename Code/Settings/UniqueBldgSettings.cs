// <copyright file="UniqueBldgSettings.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Settings/UniqueBldgSettings.cs
// Options UI and saved settings.

namespace UniqueBuildings
{
    using Colossal.IO.AssetDatabase;
    using Colossal.Json;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Modding;
    using Game.SceneFlow;
    using Game.Settings;
    using Game.UI.Localization;
    using Game.UI.Widgets;
    using Unity.Entities;

    public enum SignatureBonusMode
    {
        VanillaStacking = 0,
        FirstCopyOnly = 1,
        NoBonuses = 2,
    }

    public enum NearbySignatureMode
    {
        Vanilla = 0,
        FirstCopyOnly = 1,
        NoEffects = 2,
    }

    public enum SignatureAttractivenessMode
    {
        // Legacy v0.8.x to v0.9.0: main bonus dropdown split into 5 rules,
        // so Attractiveness can no longer follow a single dropdown.
        // Kept so old saved settings still load/migrate. Not exposed in Options.
        FollowCityWide = 0,

        // Do not renumber these values; players' saved settings depend on them.
        FirstCopyOnly = 1,
        VanillaStacking = 2,
        NoBonuses = 3,
    }

    [FileLocation("ModsSettings/RealisticSignatureBuildings/RealisticSignatureBuildings")]
    [SettingsUITabOrder(ActionsTab, StatusTab, AboutTab)]
    [SettingsUIGroupOrder(
        PlacementGroup, UnlockGroup, BonusGroup, OtherUniqueGroup, SharedEffectsGroup,
        SignatureStatusGroup, AboutInfoGroup, DebugGroup)]
    [SettingsUIShowGroupName(
        PlacementGroup, UnlockGroup, BonusGroup, OtherUniqueGroup, SharedEffectsGroup,
        SignatureStatusGroup, DebugGroup)]
    public sealed class UniqueBldgSettings : ModSetting
    {
        public const string ActionsTab = "Actions";
        public const string StatusTab = "Status";
        public const string AboutTab = "About";

        public const string BonusGroup = "Bonuses";
        public const string OtherUniqueGroup = "OtherUnique";
        public const string SharedEffectsGroup = "SharedEffects";
        public const string UnlockGroup = "Unlocks";
        public const string PlacementGroup = "Placement";
        public const string SignatureStatusGroup = "SignatureStatus";
        public const string AboutInfoGroup = "AboutInfo";
        public const string DebugGroup = "Debug";

        public UniqueBldgSettings(IMod mod)
            : base(mod)
        {
            SetDefaults();
            // Missing version in an old settings file must still trigger migration.
            SettingsVersion = 0;
        }

        // --------------------
        // Signature Bonuses
        // --------------------

        // Legacy single rule (v0.8 and older). Hidden; only read once to
        // migrate into the per-category rules below.
        [SettingsUIHidden]
        public SignatureBonusMode SignatureBonuses { get; set; }

        // 0 = legacy single rule, 1 = per-category rules, 2 = standalone attractiveness.
        [SettingsUIHidden]
        public int SettingsVersion { get; set; }

        [SettingsUIDropdown(typeof(UniqueBldgSettings), nameof(GetSignatureBonusDropdownItems))]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetResidentialSignatureBonuses))]
        [SettingsUISection(ActionsTab, BonusGroup)]
        public SignatureBonusMode ResidentialSignatureBonuses { get; set; }

        [SettingsUIDropdown(typeof(UniqueBldgSettings), nameof(GetSignatureBonusDropdownItems))]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetCommercialSignatureBonuses))]
        [SettingsUISection(ActionsTab, BonusGroup)]
        public SignatureBonusMode CommercialSignatureBonuses { get; set; }

        [SettingsUIDropdown(typeof(UniqueBldgSettings), nameof(GetSignatureBonusDropdownItems))]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetIndustrialSignatureBonuses))]
        [SettingsUISection(ActionsTab, BonusGroup)]
        public SignatureBonusMode IndustrialSignatureBonuses { get; set; }

        [SettingsUIDropdown(typeof(UniqueBldgSettings), nameof(GetSignatureBonusDropdownItems))]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetOfficeSignatureBonuses))]
        [SettingsUISection(ActionsTab, BonusGroup)]
        public SignatureBonusMode OfficeSignatureBonuses { get; set; }

        [SettingsUIDropdown(typeof(UniqueBldgSettings), nameof(GetAttractivenessDropdownItems))]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetAttractivenessBonuses))]
        [SettingsUISection(ActionsTab, SharedEffectsGroup)]
        public SignatureAttractivenessMode AttractivenessBonuses { get; set; }

        [SettingsUIDropdown(typeof(UniqueBldgSettings), nameof(GetNearbyEffectDropdownItems))]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetNearbySignatureEffects))]
        [SettingsUISection(ActionsTab, SharedEffectsGroup)]
        public NearbySignatureMode NearbySignatureEffects { get; set; }

        // --------------------
        // Other Unique buildings (not zoned Signatures)
        // --------------------

        [SettingsUIDropdown(typeof(UniqueBldgSettings), nameof(GetSignatureBonusDropdownItems))]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetOtherUniqueBonuses))]
        [SettingsUISection(ActionsTab, OtherUniqueGroup)]
        public SignatureBonusMode OtherUniqueBonuses { get; set; }

        // --------------------
        // Signature Unlocks
        // --------------------

        [SettingsUISection(ActionsTab, UnlockGroup)]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetUnlockSignatureRequirements))]
        public bool UnlockSignatureRequirements { get; set; }

        // Shown only when Signature requirement bypass is enabled.
        // Enabled by default; keep the saved preference when global suppression takes priority.
        [SettingsUISection(ActionsTab, UnlockGroup)]
        [SettingsUIHideByCondition(
            typeof(UniqueBldgSettings),
            nameof(UnlockSignatureRequirements),
            true)]
        [SettingsUIDisableByCondition(typeof(UniqueBldgSettings), nameof(HideAllSignaturePopups))]
        public bool HideBulkUnlockNotifications { get; set; }

        // Independent of the unlock bypass. Only affects Signature pop-ups.
        [SettingsUISection(ActionsTab, UnlockGroup)]
        public bool HideAllSignaturePopups { get; set; }

        // --------------------
        // Multiple Unique
        // --------------------

        [SettingsUISection(ActionsTab, PlacementGroup)]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetAllowMultipleUniqueBuildings))]
        public bool AllowMultipleUniqueBuildings { get; set; }

        [SettingsUISection(ActionsTab, PlacementGroup)]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetPreventAutomaticSignatureInfoviews))]
        public bool PreventAutomaticSignatureInfoviews { get; set; }

        // --------------------
        // Status
        // --------------------

        [Exclude]
        [SettingsUIValueVersion(typeof(UniquePlacementState), nameof(UniquePlacementState.GetUiVersion))]
        [SettingsUISection(StatusTab, SignatureStatusGroup)]
        public LocalizedString StatusPlacementRule
        {
            get
            {
                if (!IsCityLoaded())
                    return LocalizedString.Id(LocaleEN.KeyStatusNoCity);

                RefreshStatusIfNeeded();

                return UniquePlacementState.HasSnapshot
                    ? LocalizedString.Value(UniquePlacementState.StatusText)
                    : LocalizedString.Id(LocaleEN.KeyStatusLoading);
            }
        }

        [Exclude]
        [SettingsUIValueVersion(typeof(SignatureScanState), nameof(SignatureScanState.GetUiVersion))]
        [SettingsUISection(StatusTab, SignatureStatusGroup)]
        public LocalizedString StatusSignatureSummary
        {
            get
            {
                if (!IsCityLoaded())
                    return LocalizedString.Id(LocaleEN.KeyStatusLoadCity);

                RefreshStatusIfNeeded();

                if (!SignatureScanState.HasSnapshot)
                    return LocalizedString.Id(LocaleEN.KeyStatusLoading);

                return LocalizedString.Value(LocaleUtils.SafeFormat(
                    LocaleEN.KeyStatusSignatureSummaryLine,
                    "{0} placed | {1} types | {2} extra copies",
                    SignatureScanState.SignatureBuildings,
                    SignatureScanState.SignatureTypes,
                    SignatureScanState.DuplicateSignatureBuildings));
            }
        }

        [Exclude]
        [SettingsUIValueVersion(typeof(SignatureScanState), nameof(SignatureScanState.GetUiVersion))]
        [SettingsUISection(StatusTab, SignatureStatusGroup)]
        public LocalizedString StatusCityWideEffects
        {
            get
            {
                if (!IsCityLoaded())
                    return LocalizedString.Value("—");

                RefreshStatusIfNeeded();

                if (!SignatureScanState.HasSnapshot)
                    return LocalizedString.Id(LocaleEN.KeyStatusLoading);

                return LocalizedString.Value(LocaleUtils.SafeFormat(
                    LocaleEN.KeyStatusCityProvidersLine,
                    "{0}/{1} active | {2} blocked",
                    SignatureScanState.CityWideEffectProviders,
                    SignatureScanState.TotalCityWideProviders,
                    SignatureScanState.BlockedCityWideProviders));
            }
        }

        [Exclude]
        [SettingsUIValueVersion(typeof(SignatureScanState), nameof(SignatureScanState.GetUiVersion))]
        [SettingsUISection(StatusTab, SignatureStatusGroup)]
        public LocalizedString StatusOtherUniqueBonuses
        {
            get
            {
                if (!IsCityLoaded())
                    return LocalizedString.Value("—");

                RefreshStatusIfNeeded();

                if (!SignatureScanState.HasSnapshot)
                    return LocalizedString.Id(LocaleEN.KeyStatusLoading);

                return LocalizedString.Value(LocaleUtils.SafeFormat(
                    LocaleEN.KeyStatusCityProvidersLine,
                    "{0}/{1} active | {2} blocked",
                    SignatureScanState.OtherUniqueActiveProviders,
                    SignatureScanState.OtherUniqueTotalProviders,
                    SignatureScanState.OtherUniqueBlockedProviders));
            }
        }

        [Exclude]
        [SettingsUIValueVersion(typeof(SignatureScanState), nameof(SignatureScanState.GetUiVersion))]
        [SettingsUISection(StatusTab, SignatureStatusGroup)]
        public LocalizedString StatusAttractivenessMode
        {
            get
            {
                if (!IsCityLoaded())
                    return LocalizedString.Id(LocaleEN.KeyStatusNoCity);

                RefreshStatusIfNeeded();

                if (!SignatureScanState.HasSnapshot)
                    return LocalizedString.Id(LocaleEN.KeyStatusLoading);

                return LocalizedString.Id(
                    GetEnumValueLocaleID(AttractivenessBonuses));
            }
        }

        [Exclude]
        [SettingsUIValueVersion(typeof(SignatureScanState), nameof(SignatureScanState.GetUiVersion))]
        [SettingsUISection(StatusTab, SignatureStatusGroup)]
        public LocalizedString StatusParkDistrictBonus
        {
            get
            {
                if (!IsCityLoaded())
                    return LocalizedString.Value("—");

                RefreshStatusIfNeeded();

                if (!SignatureScanState.HasSnapshot || !SignatureScanState.HasParkBonus)
                    return LocalizedString.Id(LocaleEN.KeyStatusLoading);

                if (!SignatureScanState.ParkBonusActive)
                {
                    return LocalizedString.Value(LocaleUtils.SafeFormat(
                        LocaleEN.KeyStatusParkBonusNone,
                        "{0} Park districts | no city-wide park bonus yet",
                        SignatureScanState.ParkDistricts));
                }

                return LocalizedString.Value(LocaleUtils.SafeFormat(
                    LocaleEN.KeyStatusParkBonusLine,
                    "{0} Park districts | Park pride {1} | Tax tolerance {2} | Zoo graduation {3}/{4} | Maintenance {5} | Sickness {6}",
                    SignatureScanState.ParkDistricts,
                    Signed(SignatureScanState.ParkPride),
                    Signed(SignatureScanState.ParkTaxTolerance),
                    Signed(SignatureScanState.ParkZooCollege),
                    Signed(SignatureScanState.ParkZooUniversity),
                    Signed(SignatureScanState.ParkMaintenance * 100f) + "%",
                    Signed(SignatureScanState.ParkSickness * 100f) + "%"));
            }
        }

        [Exclude]
        [SettingsUIValueVersion(typeof(SignatureScanState), nameof(SignatureScanState.GetUiVersion))]
        [SettingsUISection(StatusTab, SignatureStatusGroup)]
        public LocalizedString StatusBonusCheck
        {
            get
            {
                if (!IsCityLoaded())
                    return LocalizedString.Value("—");

                if (!SignatureScanState.HasVerifyResult)
                    return LocalizedString.Id(LocaleEN.KeyStatusCheckNotRun);

                string time = SignatureScanState.VerifyTime.ToString(
                    "HH:mm", System.Globalization.CultureInfo.InvariantCulture);

                return LocalizedString.Value(LocaleUtils.SafeFormat(
                    SignatureScanState.VerifyPassed
                        ? LocaleEN.KeyStatusCheckPass
                        : LocaleEN.KeyStatusCheckFail,
                    SignatureScanState.VerifyPassed
                        ? "PASS | {0} | {1}"
                        : "CHECK – see log | {0} | {1}",
                    SignatureScanState.VerifyReason,
                    time));
            }
        }

        private static string Signed(float value)
        {
            return value.ToString(
                "+0.##;-0.##;0", System.Globalization.CultureInfo.InvariantCulture);
        }

        [Exclude]
        [SettingsUIValueVersion(typeof(UniqueModsCompatibility), nameof(UniqueModsCompatibility.GetUiVersion))]
        [SettingsUISection(StatusTab, SignatureStatusGroup)]
        public LocalizedString StatusRedundantMods =>
            UniqueModsCompatibility.HasRedundantMods
                ? LocalizedString.Value(UniqueModsCompatibility.StatusText)
                : LocalizedString.Id(LocaleEN.KeyStatusNone);

        // --------------------
        // About
        // --------------------

        [SettingsUISection(AboutTab, AboutInfoGroup)]
        public string ModNameDisplay => Mod.ModName;

        [SettingsUISection(AboutTab, AboutInfoGroup)]
        public string ModVersionDisplay =>
            $"{Mod.ModVersion} {Mod.BuildDisplayName}";

        [SettingsUIButtonGroup(DebugGroup)]
        [SettingsUIButton]
        [SettingsUISection(AboutTab, DebugGroup)]
        public bool RunStatusReportButton
        {
            set
            {
                if (!value)
                    return;

                if (!IsCityLoaded())
                {
                    LogUtils.Warn($"{Mod.ModTag} Load a city before running the status report.");
                    return;
                }

                LogUtils.Info($"{Mod.ModTag} Saved settings snapshot: version={SettingsVersion} | " +
                    $"{BonusRules.FromSettings()} | Nearby={NearbySignatureEffects} | " +
                    $"Unlock={UnlockSignatureRequirements} | HideBulkPopups={HideBulkUnlockNotifications} | " +
                    $"HideAllSignaturePopups={HideAllSignaturePopups} | " +
                    $"Multiple={AllowMultipleUniqueBuildings} | ClearView={PreventAutomaticSignatureInfoviews}.");
                RunReportSafely("city-wide status", () => GetSignatureBonusSystem()?.RunStatusReport());
                RunReportSafely("nearby status", () => GetNearbySystem()?.RunStatusReport());
                RunReportSafely("placement status", () => GetPlacementSystem()?.RunStatusReport());
                RunReportSafely("Signature popup status", () =>
                {
                    World? world = World.DefaultGameObjectInjectionWorld;
                    if (world != null && world.IsCreated)
                        world.GetExistingSystemManaged<SignaturePopupSuppressionSystem>()?.RunStatusReport();
                });
            }
        }

        [SettingsUIButtonGroup(DebugGroup)]
        [SettingsUIButton]
        [SettingsUISection(AboutTab, DebugGroup)]
        public bool RunCompareBonusModesButton
        {
            set
            {
                if (!value)
                    return;

                if (!IsCityLoaded())
                {
                    LogUtils.Warn($"{Mod.ModTag} Load a city before comparing bonus modes.");
                    return;
                }

                RunReportSafely("city-wide comparison", () => GetSignatureBonusSystem()?.RunBonusReport());
                RunReportSafely("nearby comparison", () => GetNearbySystem()?.RunNearbyReport());
            }
        }

#if DEBUG
        private void SetLogVisitorCapacityHourly(bool value)
        {
            if (value && !IsCityLoaded())
            {
                LogUtils.Warn($"{Mod.ModTag} Load a city before hourly sampling.");
                LogVisitorCapacityHourly = false;
                return;
            }

            RunReportSafely(
                "hourly sampling",
                () => GetVisitorCapacitySystem()?.SetHourlySampling(value));
        }
#endif

        [SettingsUIButtonGroup(DebugGroup)]
        [SettingsUIButton]
        [SettingsUISection(AboutTab, DebugGroup)]
        public bool RunVisitorCapacityReportButton
        {
            set
            {
                if (!value)
                    return;

                if (!IsCityLoaded())
                {
                    LogUtils.Warn($"{Mod.ModTag} Load a city before running the visitor capacity report.");
                    return;
                }

                RunReportSafely("visitor capacity", () => GetVisitorCapacitySystem()?.RunCapacityReport());
            }
        }

#if DEBUG
        // Measurement aid for long runs: the report button is one instant, and
        // occupancy moves across the day. Debug builds only, because it keeps
        // writing once started; not persisted either.
        [SettingsUISection(AboutTab, DebugGroup)]
        [SettingsUISetter(typeof(UniqueBldgSettings), nameof(SetLogVisitorCapacityHourly))]
        [Exclude]
        public bool LogVisitorCapacityHourly { get; set; }
#endif

        [SettingsUIButtonGroup(DebugGroup)]
        [SettingsUIButton]
        [SettingsUISection(AboutTab, DebugGroup)]
        public bool OpenLogButton
        {
            set
            {
                if (value)
                    ShellOpen.OpenModLogOrLogsFolder();
            }
        }

        public override void SetDefaults()
        {
            SignatureBonuses = SignatureBonusMode.FirstCopyOnly;
            // Reset uses today's defaults, not the legacy migration path.
            SettingsVersion = 2;
            ResidentialSignatureBonuses = SignatureBonusMode.FirstCopyOnly;
            CommercialSignatureBonuses = SignatureBonusMode.FirstCopyOnly;
            IndustrialSignatureBonuses = SignatureBonusMode.FirstCopyOnly;
            OfficeSignatureBonuses = SignatureBonusMode.FirstCopyOnly;
            OtherUniqueBonuses = SignatureBonusMode.FirstCopyOnly;
            AttractivenessBonuses = SignatureAttractivenessMode.FirstCopyOnly;
            NearbySignatureEffects = NearbySignatureMode.Vanilla;
            UnlockSignatureRequirements = false;
            HideBulkUnlockNotifications = true;
            HideAllSignaturePopups = false;
            AllowMultipleUniqueBuildings = true;
            PreventAutomaticSignatureInfoviews = true;
        }

        /// <summary>
        /// Brings older saved settings forward, so players keep the behaviour
        /// they had. Call after load. Version 1 copies the old single
        /// city-wide rule into every category; version 2 resolves the retired
        /// "Follow city-wide setting" Attractiveness option.
        /// </summary>
        public bool MigrateLegacySettings()
        {
            bool changed = false;
            int loadedVersion = SettingsVersion;
            SignatureBonusMode legacy = BonusRules.Normalize(SignatureBonuses);

            // v0.9.0/0.9.1 could save version 0 after a reset. Preserve any
            // non-default category choices instead of overwriting them on reboot.
            bool hasCategoryChoices =
                BonusRules.Normalize(ResidentialSignatureBonuses) != SignatureBonusMode.FirstCopyOnly ||
                BonusRules.Normalize(CommercialSignatureBonuses) != SignatureBonusMode.FirstCopyOnly ||
                BonusRules.Normalize(IndustrialSignatureBonuses) != SignatureBonusMode.FirstCopyOnly ||
                BonusRules.Normalize(OfficeSignatureBonuses) != SignatureBonusMode.FirstCopyOnly ||
                BonusRules.Normalize(OtherUniqueBonuses) != SignatureBonusMode.FirstCopyOnly;
            bool legacySingleRule = loadedVersion < 1 && !hasCategoryChoices;

            if (legacySingleRule)
            {
                ResidentialSignatureBonuses = legacy;
                CommercialSignatureBonuses = legacy;
                IndustrialSignatureBonuses = legacy;
                OfficeSignatureBonuses = legacy;
                OtherUniqueBonuses = legacy;
            }

            if (AttractivenessBonuses == SignatureAttractivenessMode.FollowCityWide)
            {
                AttractivenessBonuses = legacySingleRule
                    ? AsAttractivenessMode(legacy)
                    : SignatureAttractivenessMode.FirstCopyOnly;
                changed = true;
            }

            if (AttractivenessBonuses != SignatureAttractivenessMode.FirstCopyOnly &&
                AttractivenessBonuses != SignatureAttractivenessMode.VanillaStacking &&
                AttractivenessBonuses != SignatureAttractivenessMode.NoBonuses)
            {
                AttractivenessBonuses = SignatureAttractivenessMode.FirstCopyOnly;
                changed = true;
            }

            // Normalize invalid saved values without changing valid choices.
            SignatureBonusMode residential = BonusRules.Normalize(ResidentialSignatureBonuses);
            SignatureBonusMode commercial = BonusRules.Normalize(CommercialSignatureBonuses);
            SignatureBonusMode industrial = BonusRules.Normalize(IndustrialSignatureBonuses);
            SignatureBonusMode office = BonusRules.Normalize(OfficeSignatureBonuses);
            SignatureBonusMode other = BonusRules.Normalize(OtherUniqueBonuses);
            if (ResidentialSignatureBonuses != residential ||
                CommercialSignatureBonuses != commercial ||
                IndustrialSignatureBonuses != industrial ||
                OfficeSignatureBonuses != office ||
                OtherUniqueBonuses != other)
            {
                ResidentialSignatureBonuses = residential;
                CommercialSignatureBonuses = commercial;
                IndustrialSignatureBonuses = industrial;
                OfficeSignatureBonuses = office;
                OtherUniqueBonuses = other;
                changed = true;
            }

            if (NearbySignatureEffects != NearbySignatureMode.Vanilla &&
                NearbySignatureEffects != NearbySignatureMode.FirstCopyOnly &&
                NearbySignatureEffects != NearbySignatureMode.NoEffects)
            {
                NearbySignatureEffects = NearbySignatureMode.Vanilla;
                changed = true;
            }

            if (SettingsVersion < 2)
            {
                SettingsVersion = 2;
                changed = true;
            }

            return changed;
        }

        /// <summary>The standalone Attractiveness rule matching a city-wide rule.</summary>
        private static SignatureAttractivenessMode AsAttractivenessMode(SignatureBonusMode mode)
        {
            return mode switch
            {
                SignatureBonusMode.VanillaStacking => SignatureAttractivenessMode.VanillaStacking,
                SignatureBonusMode.NoBonuses => SignatureAttractivenessMode.NoBonuses,
                _ => SignatureAttractivenessMode.FirstCopyOnly,
            };
        }

        private void SetResidentialSignatureBonuses(int value) =>
            ApplyCategoryRule(UniqueBonusCategory.Residential, value);

        private void SetCommercialSignatureBonuses(int value) =>
            ApplyCategoryRule(UniqueBonusCategory.Commercial, value);

        private void SetIndustrialSignatureBonuses(int value) =>
            ApplyCategoryRule(UniqueBonusCategory.Industrial, value);

        private void SetOfficeSignatureBonuses(int value) =>
            ApplyCategoryRule(UniqueBonusCategory.Office, value);

        private void SetOtherUniqueBonuses(int value) =>
            ApplyCategoryRule(UniqueBonusCategory.OtherUnique, value);

        private static void ApplyCategoryRule(UniqueBonusCategory category, int value)
        {
            // The setter may run before the property is stored, so pass the
            // new value explicitly on top of the saved rules.
            GetSignatureBonusSystem()?.ApplyRulesFromOptions(
                BonusRules.FromSettings().With(category, (SignatureBonusMode)value),
                $"{category} setting changed");
        }

        private void SetAttractivenessBonuses(int value)
        {
            GetSignatureBonusSystem()?.ApplyRulesFromOptions(
                BonusRules.FromSettings().WithAttractiveness(
                    (SignatureAttractivenessMode)value),
                "Attractiveness setting changed");
        }

        private void SetNearbySignatureEffects(int value)
        {
            GetNearbySystem()?.ApplyFromOptions((NearbySignatureMode)value);
        }

        private void SetUnlockSignatureRequirements(bool value)
        {
            GetSignatureUnlockSystem()?.ScheduleReconcile(
                value,
                "Options setting changed");
        }

        private void SetAllowMultipleUniqueBuildings(bool value)
        {
            GetPlacementSystem()?.ApplyFromOptions(value);
        }




        private void SetPreventAutomaticSignatureInfoviews(bool value)
        {
            World? world = World.DefaultGameObjectInjectionWorld;
            UniqueInfoviewSuppressionSystem? system =
                world?.GetExistingSystemManaged<UniqueInfoviewSuppressionSystem>();
            if (system != null)
                system.Enabled = value;
        }

        private DropdownItem<int>[] GetSignatureBonusDropdownItems()
        {
            return new DropdownItem<int>[]
            {
                new()
                {
                    value = (int)SignatureBonusMode.FirstCopyOnly,
                    displayName = LocalizedString.Id(
                        GetEnumValueLocaleID(SignatureBonusMode.FirstCopyOnly)),
                },
                new()
                {
                    value = (int)SignatureBonusMode.NoBonuses,
                    displayName = LocalizedString.Id(
                        GetEnumValueLocaleID(SignatureBonusMode.NoBonuses)),
                },
                new()
                {
                    value = (int)SignatureBonusMode.VanillaStacking,
                    displayName = LocalizedString.Id(
                        GetEnumValueLocaleID(SignatureBonusMode.VanillaStacking)),
                },
            };
        }

        private DropdownItem<int>[] GetAttractivenessDropdownItems()
        {
            return new DropdownItem<int>[]
            {
                new()
                {
                    value = (int)SignatureAttractivenessMode.FirstCopyOnly,
                    displayName = LocalizedString.Id(
                        GetEnumValueLocaleID(SignatureAttractivenessMode.FirstCopyOnly)),
                },
                new()
                {
                    value = (int)SignatureAttractivenessMode.VanillaStacking,
                    displayName = LocalizedString.Id(
                        GetEnumValueLocaleID(SignatureAttractivenessMode.VanillaStacking)),
                },
                new()
                {
                    value = (int)SignatureAttractivenessMode.NoBonuses,
                    displayName = LocalizedString.Id(
                        GetEnumValueLocaleID(SignatureAttractivenessMode.NoBonuses)),
                },
            };
        }

        private DropdownItem<int>[] GetNearbyEffectDropdownItems()
        {
            return new DropdownItem<int>[]
            {
                new()
                {
                    value = (int)NearbySignatureMode.Vanilla,
                    displayName = LocalizedString.Id(GetEnumValueLocaleID(NearbySignatureMode.Vanilla)),
                },
                new()
                {
                    value = (int)NearbySignatureMode.FirstCopyOnly,
                    displayName = LocalizedString.Id(GetEnumValueLocaleID(NearbySignatureMode.FirstCopyOnly)),
                },
                new()
                {
                    value = (int)NearbySignatureMode.NoEffects,
                    displayName = LocalizedString.Id(GetEnumValueLocaleID(NearbySignatureMode.NoEffects)),
                },
            };
        }

        private static SignatureNearbyEffectSystem? GetNearbySystem()
        {
            World? world = World.DefaultGameObjectInjectionWorld;
            return world == null || !world.IsCreated
                ? null
                : world.GetOrCreateSystemManaged<SignatureNearbyEffectSystem>();
        }

        private static void RefreshStatusIfNeeded()
        {
            if (!IsCityLoaded())
                return;

            if (!UniquePlacementState.HasSnapshot)
            {
                GetPlacementSystem()?.ScheduleReconcile(
                    Mod.Setting?.AllowMultipleUniqueBuildings ?? true,
                    "Status opened");
            }

            GetScanSystem()?.RefreshSnapshotIfNeeded();
        }

        private static SignatureBonusSystem?
            GetSignatureBonusSystem()
        {
            World? world =
                World.DefaultGameObjectInjectionWorld;

            if (world == null || !world.IsCreated)
                return null;

            return world.GetOrCreateSystemManaged<
                SignatureBonusSystem>();
        }

        private static SignatureUnlockSystem? GetSignatureUnlockSystem()
        {
            World? world = World.DefaultGameObjectInjectionWorld;

            if (world == null || !world.IsCreated)
                return null;

            return world.GetOrCreateSystemManaged<SignatureUnlockSystem>();
        }

        private static UniquePlacementSystem? GetPlacementSystem()
        {
            World? world = World.DefaultGameObjectInjectionWorld;

            if (world == null || !world.IsCreated)
                return null;

            return world.GetOrCreateSystemManaged<UniquePlacementSystem>();
        }

        private static SignatureVisitorCapacitySystem? GetVisitorCapacitySystem()
        {
            World? world = World.DefaultGameObjectInjectionWorld;

            if (world == null || !world.IsCreated)
                return null;

            return world.GetOrCreateSystemManaged<SignatureVisitorCapacitySystem>();
        }

        private static SignatureScanSystem? GetScanSystem()
        {
            World? world = World.DefaultGameObjectInjectionWorld;

            if (world == null || !world.IsCreated)
                return null;

            return world.GetOrCreateSystemManaged<SignatureScanSystem>();
        }

        private static void RunReportSafely(string name, System.Action report)
        {
            try
            {
                report();
            }
            catch (System.Exception ex)
            {
                LogUtils.Warn($"{Mod.ModTag} {name} report failed: {ex.Message}", ex);
            }
        }

        private static bool IsCityLoaded()
        {
            GameManager? gameManager = GameManager.instance;

            return gameManager != null &&
                   gameManager.gameMode.IsGame();
        }
    }
}
