// <copyright file="SignatureVisitorCapacitySystem.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignatureVisitorCapacitySystem.cs
// Read-only survey of leisure visitor capacity. Measures how many Signature
// venues a capacity option could actually reach, before one is offered.

namespace UniqueBuildings
{
    using System.Collections.Generic;
    using Game;
    using Game.Agents;
    using Game.Buildings;
    using Game.Citizens;
    using Game.Common;
    using Game.Economy;
    using Game.Prefabs;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;

    /// <summary>
    /// Which branch of LeisureUtils.GetProviderCapacity a venue takes.
    /// </summary>
    public enum VisitorCapacityPath
    {
        // Provider rents a property, so capacity is derived from the lot:
        // VisitLocationPerCellData.m_CapacityPerCell x lot x m_SpaceMultiplier.
        // No isolated knob - m_SpaceMultiplier also sets staff, rent and rooms.
        RentedLot = 0,

        // Provider is its own visit location, so capacity is the flat
        // VisitLocationData.m_Capacity. The only term RSB could safely edit.
        OwnVisitLocation = 1,
    }

    /// <summary>One leisure provider as the capacity formula sees it.</summary>
    internal struct VisitorCapacityReading
    {
        public Entity VisitLocation;
        public Entity VisitLocationPrefab;
        public Entity Provider;
        public Entity ProviderPrefab;
        public VisitorCapacityPath Path;
        public bool IsSignature;
        public UniqueBonusCategory Category;
        public LeisureType LeisureType;
        public Resource Resource;
        public int Capacity;
        public int Visitors;

        // LocationVisitor sits on the building, so in a mixed-use building it
        // also counts the residents upstairs. Occupancy there is meaningless.
        public bool IsMixed;

        // RentedLot terms.
        public int LotX;
        public int LotZ;
        public float CapacityPerCell;
        public float SpaceMultiplier;

        // OwnVisitLocation terms. PrefabCapacity is the stored value before
        // installed upgrades combine onto it.
        public int PrefabCapacity;
        public int QueueCapacity;

        // VisitorNotifications only comes from the authored VisitLocation
        // component, never from LeisureProvider's injected VisitLocationData.
        // Without it a venue can never raise the Crowded problem icon.
        public bool CanShowCrowdedIcon;
    }

    public sealed partial class SignatureVisitorCapacitySystem : GameSystemBase
    {
        private EntityQuery m_LeisureProviderQuery;
        private EntityQuery m_EconomyParameterQuery;
        private EntityQuery m_LeisureConfigQuery;
        private EntityQuery m_LeisurePathfindQuery;

        protected override void OnCreate()
        {
            base.OnCreate();

            // Providers, not buildings: for a rented venue the LeisureProvider
            // lives on the company, and the building is only its visit location.
            m_LeisureProviderQuery = GetEntityQuery(
                new EntityQueryDesc
                {
                    All = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Game.Buildings.LeisureProvider>(),
                        ComponentType.ReadOnly<PrefabRef>(),
                    },
                    None = new ComponentType[]
                    {
                        ComponentType.ReadOnly<Deleted>(),
                        ComponentType.ReadOnly<Destroyed>(),
                        ComponentType.ReadOnly<Temp>(),
                    },
                });

            m_EconomyParameterQuery =
                GetEntityQuery(ComponentType.ReadOnly<EconomyParameterData>());

            m_LeisureConfigQuery =
                GetEntityQuery(ComponentType.ReadOnly<LeisureConfigData>());

            // Shipped crowding curve, so the report quotes the real numbers
            // instead of the field initializers in the prefab class.
            m_LeisurePathfindQuery =
                GetEntityQuery(ComponentType.ReadOnly<LeisurePathfindParametersData>());

            // Idle until something asks for it: the Debug button calls in
            // directly, and hourly sampling turns Enabled back on.
            Enabled = false;
        }

        protected override void OnUpdate()
        {
#if DEBUG
            if (m_HourlySampling)
            {
                SampleIfHourChanged();
                return;
            }
#endif

            // Nothing drives this system on its own: the report button calls in.
            Enabled = false;
        }

        /// <summary>
        /// Reads every leisure provider in the city. Returns false when the
        /// economy singleton is missing, which means no capacity can be
        /// resolved at all rather than that the city is empty.
        /// </summary>
        // The crowding curve is a city-wide singleton. RSB never writes it:
        // m_CapacityPenalty is on NCF's do-not-touch list.
        internal bool TryGetCrowdingCurve(out LeisurePathfindParametersData curve)
        {
            return m_LeisurePathfindQuery.TryGetSingleton(out curve);
        }

        internal bool TryBuildReadings(
            List<VisitorCapacityReading> readings,
            out float mixedRentPercentage,
            out int defaultVisitorCapacity)
        {
            readings.Clear();
            mixedRentPercentage = 0f;
            defaultVisitorCapacity = 0;

            if (!m_EconomyParameterQuery.TryGetSingleton(
                    out EconomyParameterData economy))
            {
                return false;
            }

            mixedRentPercentage = economy.m_MixedBuildingCompanyRentPercentage;

            // Vanilla falls back to 15 when the config is missing.
            defaultVisitorCapacity =
                m_LeisureConfigQuery.TryGetSingleton(out LeisureConfigData config)
                    ? config.m_DefaultVisitorCapacity
                    : 15;

            CompleteDependency();

            SignatureBonusSystem? bonuses =
                World.GetExistingSystemManaged<SignatureBonusSystem>();

            using NativeArray<Entity> providers =
                m_LeisureProviderQuery.ToEntityArray(Allocator.Temp);

            foreach (Entity provider in providers)
            {
                if (!EntityManager.HasComponent<PrefabRef>(provider))
                    continue;

                Entity providerPrefab =
                    EntityManager.GetComponentData<PrefabRef>(provider).m_Prefab;

                Entity visitLocation = GetVisitLocation(provider);
                if (visitLocation == Entity.Null ||
                    !EntityManager.Exists(visitLocation) ||
                    !EntityManager.HasComponent<PrefabRef>(visitLocation))
                {
                    continue;
                }

                Entity visitLocationPrefab =
                    EntityManager.GetComponentData<PrefabRef>(visitLocation).m_Prefab;

                VisitorCapacityReading reading = default;
                reading.Provider = provider;
                reading.ProviderPrefab = providerPrefab;
                reading.VisitLocation = visitLocation;
                reading.VisitLocationPrefab = visitLocationPrefab;
                reading.Path = visitLocation != provider
                    ? VisitorCapacityPath.RentedLot
                    : VisitorCapacityPath.OwnVisitLocation;

                // Signature marks the building, never the renting company.
                reading.IsSignature =
                    EntityManager.HasComponent<Signature>(visitLocation);

                reading.Category = bonuses != null
                    ? bonuses.GetBonusCategory(visitLocation, visitLocationPrefab)
                    : UniqueBonusCategory.OtherUnique;

                if (EntityManager.HasComponent<LeisureProviderData>(providerPrefab))
                {
                    LeisureProviderData leisure =
                        EntityManager.GetComponentData<LeisureProviderData>(
                            providerPrefab);
                    reading.LeisureType = leisure.m_LeisureType;
                    reading.Resource = leisure.m_Resources;
                }

                // Same helper the simulation and the developer panel use, so
                // the numbers match what the game acts on.
                LeisureUtils.GetProviderVisitors(
                    EntityManager,
                    provider,
                    providerPrefab,
                    mixedRentPercentage,
                    out int visitors,
                    out int capacity);
                reading.Visitors = visitors;
                reading.Capacity = capacity;

                FillPathTerms(ref reading);

                readings.Add(reading);
            }

            return true;
        }

        /// <summary>
        /// Mirrors LeisureUtils.GetVisitLocation: a renting provider reports
        /// the property it occupies, anything else reports itself.
        /// </summary>
        private Entity GetVisitLocation(Entity provider)
        {
            return EntityManager.HasComponent<PropertyRenter>(provider)
                ? EntityManager.GetComponentData<PropertyRenter>(provider).m_Property
                : provider;
        }

        private void FillPathTerms(ref VisitorCapacityReading reading)
        {
            Entity queuePrefab = reading.Path == VisitorCapacityPath.RentedLot
                ? reading.VisitLocationPrefab
                : reading.ProviderPrefab;

            if (EntityManager.HasComponent<AmusementRideData>(queuePrefab))
            {
                reading.QueueCapacity =
                    EntityManager.GetComponentData<AmusementRideData>(
                        queuePrefab).m_QueueCapacity;
            }

            // Both paths: the icon and the resident-counting caveat belong to
            // the building, not to whichever branch set its capacity.
            reading.CanShowCrowdedIcon =
                EntityManager.HasComponent<VisitorNotifications>(
                    reading.VisitLocation);

            if (EntityManager.HasComponent<BuildingPropertyData>(
                    reading.VisitLocationPrefab))
            {
                BuildingPropertyData properties =
                    EntityManager.GetComponentData<BuildingPropertyData>(
                        reading.VisitLocationPrefab);
                reading.SpaceMultiplier = properties.m_SpaceMultiplier;
                reading.IsMixed = PropertyUtils.IsMixedBuilding(properties);
            }

            if (reading.Path == VisitorCapacityPath.RentedLot)
            {
                if (EntityManager.HasComponent<VisitLocationPerCellData>(
                        reading.ProviderPrefab))
                {
                    reading.CapacityPerCell =
                        EntityManager.GetComponentData<VisitLocationPerCellData>(
                            reading.ProviderPrefab).m_CapacityPerCell;
                }

                if (EntityManager.HasComponent<BuildingData>(
                        reading.VisitLocationPrefab))
                {
                    BuildingData building =
                        EntityManager.GetComponentData<BuildingData>(
                            reading.VisitLocationPrefab);
                    reading.LotX = building.m_LotSize.x;
                    reading.LotZ = building.m_LotSize.y;
                }

                return;
            }

            if (EntityManager.HasComponent<VisitLocationData>(reading.ProviderPrefab))
            {
                reading.PrefabCapacity =
                    EntityManager.GetComponentData<VisitLocationData>(
                        reading.ProviderPrefab).m_Capacity;
            }
        }
    }
}
