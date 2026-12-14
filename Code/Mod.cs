// <copyright file="Mod.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Mod.cs
// Entry point for Realistic Signature Buildings mod.

namespace UniqueBuildings
{
    using System;
    using System.Reflection;
    using Colossal.IO.AssetDatabase;
    using Colossal.Localization;
    using Colossal.Logging;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Buildings;
    using Game.Common;
    using Game.Modding;
    using Game.SceneFlow;
    using Game.Simulation;
    using Game.Tools;
    using Game.UI.InGame;
    using Unity.Entities;

    public sealed class Mod : IMod
    {
        public const string ModName = "Realistic Signature Buildings";
        public const string ShortName = "Realistic Signature";
        public const string ModId = "RealisticSignatureBuildings";
        public const string LogName = "RealisticSignatureBuildings";
        public const string ModTag = "[RSB]";

#if DEBUG
        private const string kBuildType = "DEBUG";
#else
        private const string kBuildType = "RELEASE";
#endif

        private static bool s_BannerLogged;

        public static readonly string ModVersion =
            Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "0.1.0";

        public static readonly ILog s_Log =
            LogManager.GetLogger(LogName).SetShowsErrorsInUI(false);

        public static UniqueBldgSettings? Setting { get; private set; }
        public static string BuildDisplayName =>
            kBuildType == "RELEASE" ? "Release" : "Debug";

        public void OnLoad(UpdateSystem updateSystem)
        {
            ShellOpen.Configure(s_Log, LogName, ModTag);

            if (!s_BannerLogged)
            {
                s_BannerLogged = true;

                LogUtils.Info(
                    $"{ModName} {ModTag} v{ModVersion} [{kBuildType}] OnLoad");
            }

            GameManager? gameManager = GameManager.instance;

            if (gameManager == null)
            {
                LogUtils.Warn(
                    $"{ModTag} GameManager.instance is null; " +
                    $"{ModName} cannot initialize.");

                return;
            }

            try
            {
                ToggleableOverlaysCompatibility.Initialize();
            }
            catch (Exception ex)
            {
                LogUtils.Warn(
                    $"{ModTag} Could not watch mod-set changes.", ex);
            }

            UniqueBldgSettings setting = new(this);
            Setting = setting;

            try
            {
                LocalizationManager? localizationManager =
                    gameManager.localizationManager;

                if (localizationManager == null)
                {
                    LogUtils.Warn(
                        $"{ModTag} LocalizationManager is null; " +
                        "locale sources were not registered.");
                }
                else
                {
                    localizationManager.AddSource(
                        "en-US",
                        new LocaleEN(setting));
                    localizationManager.AddSource("fr-FR", new LocaleFR(setting));
                    localizationManager.AddSource("es-ES", new LocaleES(setting));
                    localizationManager.AddSource("de-DE", new LocaleDE(setting));
                    localizationManager.AddSource("it-IT", new LocaleIT(setting));
                    localizationManager.AddSource("ja-JP", new LocaleJA(setting));
                    localizationManager.AddSource("ko-KR", new LocaleKO(setting));
                    localizationManager.AddSource("pl-PL", new LocalePL(setting));
                    localizationManager.AddSource("pt-BR", new LocalePT_BR(setting));
                    localizationManager.AddSource("pt-PT", new LocalePT_PT(setting));
                    localizationManager.AddSource("zh-HANS", new LocaleZH_HANS(setting));
                    localizationManager.AddSource("zh-HANT", new LocaleZH_HANT(setting));
                    localizationManager.AddSource("th-TH", new LocaleTH(setting));
                    localizationManager.AddSource("vi-VN", new LocaleVI(setting));
                    localizationManager.AddSource("tr-TR", new LocaleTR(setting));
                }
            }
            catch (Exception ex)
            {
                LogUtils.Warn(
                    $"{ModTag} Localization registration failed: " +
                    $"{ex.GetType().Name}: {ex.Message}",
                    ex);
            }

            try
            {
                UniqueBldgSettings defaults = new(this);

                AssetDatabase.global.LoadSettings(
                    ModId,
                    setting,
                    defaults,
                    userSetting: true);

                if (setting.MigrateLegacySettings())
                {
                    setting.ApplyAndSave();
                    LogUtils.Info(
                        $"{ModTag} Settings migrated to version {setting.SettingsVersion}: " +
                        $"Residential={setting.ResidentialSignatureBonuses}, " +
                        $"Commercial={setting.CommercialSignatureBonuses}, " +
                        $"Industrial={setting.IndustrialSignatureBonuses}, " +
                        $"Office={setting.OfficeSignatureBonuses}, " +
                        $"OtherUnique={setting.OtherUniqueBonuses}, " +
                        $"Attractiveness={setting.AttractivenessBonuses}.");
                }
            }
            catch (Exception ex)
            {
                LogUtils.Warn(
                    $"{ModTag} LoadSettings failed; using defaults.",
                    ex);
            }

            try
            {
                setting.RegisterInOptionsUI();
            }
            catch (Exception ex)
            {
                LogUtils.Warn(
                    $"{ModTag} RegisterInOptionsUI failed; " +
                    "mod options may be missing.",
                    ex);
            }

            updateSystem.UpdateAt<SignatureUnlockSystem>(
                SystemUpdatePhase.PrefabUpdate);

            updateSystem.UpdateBefore<SignaturePopupSuppressionSystem, SignatureBuildingUISystem>(
                SystemUpdatePhase.UIUpdate);

            updateSystem.UpdateAt<UniquePlacementSystem>(
                SystemUpdatePhase.PrefabUpdate);

            updateSystem.UpdateAfter<UniqueAssetTrackingRepairSystem, UniqueAssetTrackingSystem>(
                SystemUpdatePhase.ModificationEnd);

            updateSystem.UpdateAt<SignatureBonusSystem>(
                SystemUpdatePhase.PrefabUpdate);

            updateSystem.UpdateAt<SignatureBonusWatchSystem>(
                SystemUpdatePhase.ModificationEnd);

            updateSystem.UpdateAfter<
                SignatureBonusSystem,
                SignatureBonusWatchSystem>(
                    SystemUpdatePhase.ModificationEnd);

            updateSystem.UpdateAfter<
                SignatureCityModifierFilterSystem,
                ModificationBarrier4>(
                    SystemUpdatePhase.Modification4);

            updateSystem.UpdateAfter<
                SignatureCityModifierFilterSystem,
                CityModifierUpdateSystem>(
                    SystemUpdatePhase.GameSimulation);

            updateSystem.UpdateAfter<
                SignatureNearbyEffectSystem,
                LocalEffectSystem>(
                    SystemUpdatePhase.Modification5);

            // Vanilla periodically refreshes non-PlaceableZoned local
            // effects, so reapply non-Vanilla Unique rules afterward.
            updateSystem.UpdateAfter<
                SignatureNearbyEffectSystem,
                LocalEffectUpdateSystem>(
                    SystemUpdatePhase.GameSimulation);

            updateSystem.UpdateAt<SignatureScanSystem>(
                SystemUpdatePhase.PrefabUpdate);

            // Read-only survey, parked until the Debug tab asks for it. Only
            // Debug builds tick it, for hourly sampling.
            updateSystem.UpdateAt<SignatureVisitorCapacitySystem>(
#if DEBUG
                SystemUpdatePhase.GameSimulation);
#else
                SystemUpdatePhase.PrefabUpdate);
#endif

            // Experimental non-Harmony alternative; ToolSystem reads
            // its selected tool's infoview after this phase completes.
            updateSystem.UpdateAfter<
                UniqueInfoviewSuppressionSystem,
                ObjectToolSystem>(SystemUpdatePhase.ToolUpdate);

        }

        public void OnDispose()
        {
            try
            {
                ToggleableOverlaysCompatibility.Dispose();
            }
            catch (Exception ex)
            {
                LogUtils.Warn($"{ModTag} Could not stop watching mod-set changes.", ex);
            }

            World? world = World.DefaultGameObjectInjectionWorld;
            if (world != null && world.IsCreated)
            {
                TryDisposeStep("signature unlocks", () =>
                    world.GetExistingSystemManaged<SignatureUnlockSystem>()?.RestoreOwnedChangesForDispose());
                TryDisposeStep("unique placement", () =>
                    world.GetExistingSystemManaged<UniquePlacementSystem>()?.RestoreOwnedChangesForDispose());
                TryDisposeStep("city-wide bonuses", () =>
                    world.GetExistingSystemManaged<SignatureBonusSystem>()?.RestoreOwnedChangesForDispose());
                TryDisposeStep("nearby effects", () =>
                    world.GetExistingSystemManaged<SignatureNearbyEffectSystem>()?.RestoreForDispose());
            }

            TryDisposeStep("Options", () => Setting?.UnregisterInOptionsUI());
            Setting = null;

            UniquePlacementState.Clear();
            SignatureScanState.Clear();
            SignatureScanState.ClearVerifyResult();
        }

        private static void TryDisposeStep(string name, Action restore)
        {
            try
            {
                restore();
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce("dispose-" + name,
                    () => $"{ModTag} Cleanup of {name} failed: {ex.Message}", ex);
            }
        }
    }
}
