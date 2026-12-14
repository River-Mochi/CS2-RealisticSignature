// <copyright file="LocaleTranslatedSource.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleTranslatedSource.cs
// Entries follow the Options section order in LocaleEN.cs.
// LocaleEN.cs remains the source of truth.
// Index 16 is retired (the removed "Follow city-wide setting" option);
// it stays reserved so later indexes never shift.

namespace UniqueBuildings
{
    using System;
    using System.Collections.Generic;
    using Colossal;

    public abstract class LocaleTranslatedSource : IDictionarySource
    {
        private readonly UniqueBldgSettings m_Setting;

        protected LocaleTranslatedSource(UniqueBldgSettings setting)
        {
            m_Setting = setting;
        }

        protected abstract string[] Text { get; }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            string[] t = Text;
            if (t.Length != 94)
                throw new InvalidOperationException("Signature locale must have all 94 entries.");

            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), t[0] },
                { m_Setting.GetOptionTabLocaleID(UniqueBldgSettings.ActionsTab), t[1] },
                { m_Setting.GetOptionTabLocaleID(UniqueBldgSettings.StatusTab), t[64] },
                { m_Setting.GetOptionTabLocaleID(UniqueBldgSettings.AboutTab), t[2] },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.BonusGroup), t[3] },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.OtherUniqueGroup), t[65] },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.UnlockGroup), t[4] },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.PlacementGroup), t[5] },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.SharedEffectsGroup), t[87] },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.SignatureStatusGroup), t[6] },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.AboutInfoGroup), t[7] },
                { m_Setting.GetOptionGroupLocaleID(UniqueBldgSettings.DebugGroup), t[8] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.SignatureBonuses)), t[9] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.SignatureBonuses)), t[10] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.ResidentialSignatureBonuses)), t[66] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.ResidentialSignatureBonuses)), t[67] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.CommercialSignatureBonuses)), t[68] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.CommercialSignatureBonuses)), t[69] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.IndustrialSignatureBonuses)), t[70] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.IndustrialSignatureBonuses)), t[71] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.OfficeSignatureBonuses)), t[72] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.OfficeSignatureBonuses)), t[73] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.OtherUniqueBonuses)), t[74] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.OtherUniqueBonuses)), t[75] },
                { m_Setting.GetEnumValueLocaleID(SignatureBonusMode.FirstCopyOnly), t[11] },
                { m_Setting.GetEnumValueLocaleID(SignatureBonusMode.NoBonuses), t[12] },
                { m_Setting.GetEnumValueLocaleID(SignatureBonusMode.VanillaStacking), t[13] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.AttractivenessBonuses)), t[14] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.AttractivenessBonuses)), t[15] },
                { m_Setting.GetEnumValueLocaleID(SignatureAttractivenessMode.FirstCopyOnly), t[17] },
                { m_Setting.GetEnumValueLocaleID(SignatureAttractivenessMode.VanillaStacking), t[18] },
                { m_Setting.GetEnumValueLocaleID(SignatureAttractivenessMode.NoBonuses), t[19] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.NearbySignatureEffects)), t[20] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.NearbySignatureEffects)), t[21] },
                { m_Setting.GetEnumValueLocaleID(NearbySignatureMode.Vanilla), t[22] },
                { m_Setting.GetEnumValueLocaleID(NearbySignatureMode.FirstCopyOnly), t[23] },
                { m_Setting.GetEnumValueLocaleID(NearbySignatureMode.NoEffects), t[24] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.UnlockSignatureRequirements)), t[25] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.UnlockSignatureRequirements)), t[26] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.HideBulkUnlockNotifications)), t[27] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.HideBulkUnlockNotifications)), t[28] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.HideAllSignaturePopups)), t[88] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.HideAllSignaturePopups)), t[89] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.AllowMultipleUniqueBuildings)), t[29] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.AllowMultipleUniqueBuildings)), t[30] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.PreventAutomaticSignatureInfoviews)), t[31] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.PreventAutomaticSignatureInfoviews)), t[32] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusPlacementRule)), t[33] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusPlacementRule)), t[34] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusSignatureSummary)), t[35] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusSignatureSummary)), t[36] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusCityWideEffects)), t[37] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusCityWideEffects)), t[38] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusOtherUniqueBonuses)), t[39] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusOtherUniqueBonuses)), t[40] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusAttractivenessMode)), t[76] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusAttractivenessMode)), t[77] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusParkDistrictBonus)), t[78] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusParkDistrictBonus)), t[79] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusBonusCheck)), t[80] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusBonusCheck)), t[81] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.StatusRedundantMods)), t[41] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.StatusRedundantMods)), t[42] },
                { LocaleEN.KeyStatusNoCity, t[43] },
                { LocaleEN.KeyStatusLoading, t[44] },
                { LocaleEN.KeyStatusLoadCity, t[45] },
                { LocaleEN.KeyStatusMultipleAllowed, t[46] },
                { LocaleEN.KeyStatusAllowedByAnarchy, t[47] },
                { LocaleEN.KeyStatusAllowedByAnotherMod, t[48] },
                { LocaleEN.KeyStatusOneOfEach, t[49] },
                { LocaleEN.KeyStatusMixedRules, t[50] },
                { LocaleEN.KeyStatusSignatureSummaryLine, t[51] },
                { LocaleEN.KeyStatusCityProvidersLine, t[52] },
                { LocaleEN.KeyStatusNone, t[53] },
                { LocaleEN.KeyStatusParkBonusNone, t[82] },
                { LocaleEN.KeyStatusParkBonusLine, t[83] },
                { LocaleEN.KeyStatusCheckNotRun, t[84] },
                { LocaleEN.KeyStatusCheckPass, t[85] },
                { LocaleEN.KeyStatusCheckFail, t[86] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.ModNameDisplay)), t[54] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.ModNameDisplay)), t[55] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.ModVersionDisplay)), t[56] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.ModVersionDisplay)), t[57] },
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.RunStatusReportButton)), t[58] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.RunStatusReportButton)), t[59] },
#if DEBUG
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.RunCompareBonusModesButton)), t[60] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.RunCompareBonusModesButton)), t[61] },
#endif
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.RunVisitorCapacityReportButton)), t[90] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.RunVisitorCapacityReportButton)), t[91] },
#if DEBUG
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.LogVisitorCapacityHourly)), t[92] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.LogVisitorCapacityHourly)), t[93] },
#endif
                { m_Setting.GetOptionLabelLocaleID(nameof(UniqueBldgSettings.OpenLogButton)), t[62] },
                { m_Setting.GetOptionDescLocaleID(nameof(UniqueBldgSettings.OpenLogButton)), t[63] },
            };
        }

        public void Unload()
        {
        }
    }
}
