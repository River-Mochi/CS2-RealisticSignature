// <copyright file="BonusRules.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/BonusRules.cs
// Per-category city-wide bonus rules (Signature by zone + Other Unique).

namespace UniqueBuildings
{
    /// <summary>
    /// Bonus category of a placed Unique or Signature building.
    /// Signature buildings use their zone (Office = industrial zone with the
    /// Office flag, as in vanilla ZoneData.IsOffice). Non-Signature Unique
    /// buildings (City Hall, banks, administration) are OtherUnique.
    /// </summary>
    public enum UniqueBonusCategory
    {
        Residential = 0,
        Commercial = 1,
        Industrial = 2,
        Office = 3,
        OtherUnique = 4,
    }

    internal readonly struct BonusRules
    {
        public static readonly UniqueBonusCategory[] AllCategories =
        {
            UniqueBonusCategory.Residential,
            UniqueBonusCategory.Commercial,
            UniqueBonusCategory.Industrial,
            UniqueBonusCategory.Office,
            UniqueBonusCategory.OtherUnique,
        };

        private readonly SignatureBonusMode m_Residential;
        private readonly SignatureBonusMode m_Commercial;
        private readonly SignatureBonusMode m_Industrial;
        private readonly SignatureBonusMode m_Office;
        private readonly SignatureBonusMode m_OtherUnique;

        public BonusRules(
            SignatureBonusMode residential,
            SignatureBonusMode commercial,
            SignatureBonusMode industrial,
            SignatureBonusMode office,
            SignatureBonusMode otherUnique,
            SignatureAttractivenessMode attractiveness)
        {
            m_Residential = Normalize(residential);
            m_Commercial = Normalize(commercial);
            m_Industrial = Normalize(industrial);
            m_Office = Normalize(office);
            m_OtherUnique = Normalize(otherUnique);
            Attractiveness = NormalizeAttractiveness(attractiveness);
        }

        public SignatureAttractivenessMode Attractiveness { get; }

        /// <summary>No bonus of any category is filtered.</summary>
        public bool AllVanilla
        {
            get
            {
                foreach (UniqueBonusCategory category in AllCategories)
                {
                    if (CityMode(category) != SignatureBonusMode.VanillaStacking ||
                        AttractivenessMode(category) != SignatureBonusMode.VanillaStacking)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// True when Attractiveness needs its own suppression tags because at
        /// least one category uses a different Attractiveness rule.
        /// </summary>
        public bool AttractivenessIndependent
        {
            get
            {
                foreach (UniqueBonusCategory category in AllCategories)
                {
                    if (AttractivenessMode(category) != CityMode(category))
                        return true;
                }

                return false;
            }
        }

        public static BonusRules FromSettings()
        {
            UniqueBldgSettings? s = Mod.Setting;
            if (s == null)
            {
                return Uniform(
                    SignatureBonusMode.FirstCopyOnly,
                    SignatureAttractivenessMode.FirstCopyOnly);
            }

            return new BonusRules(
                s.ResidentialSignatureBonuses,
                s.CommercialSignatureBonuses,
                s.IndustrialSignatureBonuses,
                s.OfficeSignatureBonuses,
                s.OtherUniqueBonuses,
                s.AttractivenessBonuses);
        }

        public static BonusRules Uniform(
            SignatureBonusMode mode,
            SignatureAttractivenessMode attractiveness)
        {
            return new BonusRules(mode, mode, mode, mode, mode, attractiveness);
        }

        public BonusRules With(UniqueBonusCategory category, SignatureBonusMode mode)
        {
            return new BonusRules(
                category == UniqueBonusCategory.Residential ? mode : m_Residential,
                category == UniqueBonusCategory.Commercial ? mode : m_Commercial,
                category == UniqueBonusCategory.Industrial ? mode : m_Industrial,
                category == UniqueBonusCategory.Office ? mode : m_Office,
                category == UniqueBonusCategory.OtherUnique ? mode : m_OtherUnique,
                Attractiveness);
        }

        public BonusRules WithAttractiveness(SignatureAttractivenessMode attractiveness)
        {
            return new BonusRules(
                m_Residential, m_Commercial, m_Industrial, m_Office, m_OtherUnique,
                attractiveness);
        }

        public SignatureBonusMode CityMode(UniqueBonusCategory category)
        {
            return category switch
            {
                UniqueBonusCategory.Residential => m_Residential,
                UniqueBonusCategory.Commercial => m_Commercial,
                UniqueBonusCategory.Industrial => m_Industrial,
                UniqueBonusCategory.Office => m_Office,
                _ => m_OtherUnique,
            };
        }

        /// <summary>
        /// City-wide Attractiveness rule. The same rule applies to every
        /// category: Attractiveness has its own standalone setting.
        /// </summary>
        public SignatureBonusMode AttractivenessMode(UniqueBonusCategory category)
        {
            return Attractiveness switch
            {
                SignatureAttractivenessMode.VanillaStacking => SignatureBonusMode.VanillaStacking,
                SignatureAttractivenessMode.NoBonuses => SignatureBonusMode.NoBonuses,
                _ => SignatureBonusMode.FirstCopyOnly,
            };
        }

        public static bool ShouldSuppress(SignatureBonusMode mode, bool isFirstCopy)
        {
            return mode == SignatureBonusMode.NoBonuses ||
                   (mode == SignatureBonusMode.FirstCopyOnly && !isFirstCopy);
        }

        public override string ToString()
        {
            return $"Residential={m_Residential}, Commercial={m_Commercial}, " +
                $"Industrial={m_Industrial}, Office={m_Office}, " +
                $"OtherUnique={m_OtherUnique}, Attractiveness={Attractiveness}";
        }

        public static SignatureBonusMode Normalize(SignatureBonusMode mode)
        {
            return mode == SignatureBonusMode.VanillaStacking ||
                   mode == SignatureBonusMode.NoBonuses
                ? mode
                : SignatureBonusMode.FirstCopyOnly;
        }

        // FollowCityWide is retired (see MigrateLegacySettings); a stale saved
        // value falls back to First copy only.
        private static SignatureAttractivenessMode NormalizeAttractiveness(
            SignatureAttractivenessMode mode)
        {
            return mode == SignatureAttractivenessMode.VanillaStacking ||
                   mode == SignatureAttractivenessMode.NoBonuses
                ? mode
                : SignatureAttractivenessMode.FirstCopyOnly;
        }
    }
}
