// <copyright file="SignatureScanState.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignatureScanState.cs
// Cached Signature Status snapshot for the Options UI.

namespace UniqueBuildings
{
    using CS2Shared.RiverMochi;

    internal static class SignatureScanState
    {
        private static int s_UiVersion;

        public static bool HasSnapshot { get; private set; }

        public static uint LastSnapshotSimulationFrame { get; private set; } =
            uint.MaxValue;

        public static int SignatureBuildings { get; private set; }

        public static int SignatureTypes { get; private set; }

        public static int CityWideEffectProviders { get; private set; }

        public static int DuplicateCityWideProviders { get; private set; }

        public static int TotalCityWideProviders { get; private set; }

        public static int OtherUniqueActiveProviders { get; private set; }

        public static int OtherUniqueTotalProviders { get; private set; }

        // 1.7 Park (leisure) district city bonus, same inputs as vanilla.
        public static bool HasParkBonus { get; private set; }

        public static int ParkDistricts { get; private set; }

        public static float ParkPride { get; private set; }

        public static float ParkTaxTolerance { get; private set; }

        public static float ParkMaintenance { get; private set; }

        public static float ParkSickness { get; private set; }

        public static float ParkZooCollege { get; private set; }

        public static float ParkZooUniversity { get; private set; }

        // Last [1.7 Verify] result. Kept across Clear(): Clear() runs on every
        // bonus reconcile, but the check result only changes on a vanilla tick.
        public static bool HasVerifyResult { get; private set; }

        public static bool VerifyPassed { get; private set; }

        public static string VerifyReason { get; private set; } = string.Empty;

        public static System.DateTime VerifyTime { get; private set; }

        public static bool ParkBonusActive =>
            ParkPride != 0f || ParkTaxTolerance != 0f || ParkMaintenance != 0f ||
            ParkSickness != 0f || ParkZooCollege != 0f || ParkZooUniversity != 0f;

        public static int OtherUniqueBlockedProviders =>
            System.Math.Max(0, OtherUniqueTotalProviders - OtherUniqueActiveProviders);

        public static int BlockedCityWideProviders =>
            System.Math.Max(0, TotalCityWideProviders - CityWideEffectProviders);

        public static int DuplicateSignatureBuildings
        {
            get
            {
                int duplicates =
                    SignatureBuildings - SignatureTypes;

                return duplicates > 0 ? duplicates : 0;
            }
        }

        public static int GetUiVersion()
        {
            return unchecked((s_UiVersion * 397) + LocaleUtils.GetLocaleVersion());
        }

        public static bool NeedsRefresh(uint simulationFrame)
        {
            return !HasSnapshot ||
                   LastSnapshotSimulationFrame != simulationFrame;
        }

        public static void SetSnapshot(
            uint simulationFrame,
            int signatureBuildings,
            int signatureTypes,
            int cityWideEffectProviders,
            int duplicateCityWideProviders,
            int totalCityWideProviders,
            int otherUniqueActiveProviders,
            int otherUniqueTotalProviders)
        {
            LastSnapshotSimulationFrame = simulationFrame;

            SignatureBuildings = signatureBuildings;
            SignatureTypes = signatureTypes;
            CityWideEffectProviders = cityWideEffectProviders;
            DuplicateCityWideProviders = duplicateCityWideProviders;
            TotalCityWideProviders = totalCityWideProviders;
            OtherUniqueActiveProviders = otherUniqueActiveProviders;
            OtherUniqueTotalProviders = otherUniqueTotalProviders;

            HasSnapshot = true;
            s_UiVersion++;
        }

        public static void SetParkBonus(
            int districts,
            float parkPride,
            float taxTolerance,
            float maintenance,
            float sickness,
            float zooCollege,
            float zooUniversity)
        {
            HasParkBonus = true;
            ParkDistricts = districts;
            ParkPride = parkPride;
            ParkTaxTolerance = taxTolerance;
            ParkMaintenance = maintenance;
            ParkSickness = sickness;
            ParkZooCollege = zooCollege;
            ParkZooUniversity = zooUniversity;
        }

        public static void SetVerifyResult(bool passed, string reason)
        {
            System.DateTime now = System.DateTime.Now;
            bool changed = !HasVerifyResult || VerifyPassed != passed ||
                VerifyReason != reason || VerifyTime.ToString("HH:mm") != now.ToString("HH:mm");

            HasVerifyResult = true;
            VerifyPassed = passed;
            VerifyReason = reason ?? string.Empty;
            VerifyTime = now;

            // Debug builds check every 256 ticks; refresh the UI only on change.
            if (changed)
                s_UiVersion++;
        }

        public static void ClearVerifyResult()
        {
            HasVerifyResult = false;
            VerifyPassed = false;
            VerifyReason = string.Empty;
            s_UiVersion++;
        }

        public static void Clear()
        {
            HasSnapshot = false;
            LastSnapshotSimulationFrame = uint.MaxValue;

            SignatureBuildings = 0;
            SignatureTypes = 0;
            CityWideEffectProviders = 0;
            DuplicateCityWideProviders = 0;
            TotalCityWideProviders = 0;
            OtherUniqueActiveProviders = 0;
            OtherUniqueTotalProviders = 0;
            HasParkBonus = false;

            s_UiVersion++;
        }
    }
}
