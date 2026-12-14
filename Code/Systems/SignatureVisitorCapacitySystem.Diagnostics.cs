// <copyright file="SignatureVisitorCapacitySystem.Diagnostics.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignatureVisitorCapacitySystem.Diagnostics.cs
// One-click visitor-capacity survey to the log. Writes nothing.

namespace UniqueBuildings
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Prefabs;
    using Game.SceneFlow;
    using Unity.Entities;

    public sealed partial class SignatureVisitorCapacitySystem
    {
        // Enough rows to judge the split without flooding the log.
        private const int MaxListedVenues = 120;

        public void RunCapacityReport()
        {
            if (GameManager.instance?.gameMode.IsGame() != true)
            {
                LogUtils.Warn(
                    $"{Mod.ModTag} Load a city before running the visitor capacity report.");
                return;
            }

            List<VisitorCapacityReading> readings = new();
            if (!TryBuildReadings(
                    readings,
                    out float mixedRentPercentage,
                    out int defaultVisitorCapacity))
            {
                LogUtils.Warn(
                    $"{Mod.ModTag} Visitor capacity report skipped: " +
                    "economy parameters are not loaded yet. " +
                    "Unpause the game for a few seconds and try again.");
                return;
            }

            StringBuilder report = new();
            report.AppendLine("===== SIGNATURE VISITOR CAPACITY (READ ONLY) =====");
            report.AppendLine(
                $"Mixed-building company rent share: {F2(mixedRentPercentage)} | " +
                $"LeisureConfig default visitor capacity: {defaultVisitorCapacity}");

            if (readings.Count == 0)
            {
                report.AppendLine("No leisure providers in this city.");
                report.AppendLine("===== END SIGNATURE VISITOR CAPACITY =====");
                LogUtils.Info($"{Mod.ModTag} {report.ToString().TrimEnd()}");
                return;
            }

            AppendTotals(readings, report);
            AppendOccupancyDistribution(readings, report);
            AppendSignatureVenues(readings, report);
            AppendNotes(readings, report);

            report.AppendLine("Report did not change any settings, prefabs or capacities.");
            report.AppendLine("===== END SIGNATURE VISITOR CAPACITY =====");
            LogUtils.Info($"{Mod.ModTag} {report.ToString().TrimEnd()}");
        }

        private static void AppendTotals(
            List<VisitorCapacityReading> readings,
            StringBuilder report)
        {
            int signatureCount = 0;
            int signatureRented = 0;
            int signatureOwn = 0;
            int signatureRentedCapacity = 0;
            int signatureOwnCapacity = 0;
            int signatureCapacity = 0;
            int ordinaryCount = 0;
            int ordinaryCapacity = 0;
            int cityCapacity = 0;
            int mixedCount = 0;

            // Occupancy is only read off standalone buildings: LocationVisitor
            // sits on the building, so a mixed-use lot also counts residents.
            int standaloneSignatureVisitors = 0;
            int standaloneOrdinaryVisitors = 0;

            // One lot can host two providers with different leisure types: a
            // renter company on PATH1 and the building's own visit location on
            // PATH2. LocationVisitor sits on the location, so both providers
            // read the same visitors. Seats are per provider and do add up,
            // but visitors must be counted once per location or the total is
            // inflated by every shared lot.
            HashSet<Entity> countedVisitLocations = new HashSet<Entity>();
            int sharedLocations = 0;

            foreach (VisitorCapacityReading reading in readings)
            {
                cityCapacity += reading.Capacity;

                bool firstForLocation = countedVisitLocations.Add(reading.VisitLocation);
                if (!firstForLocation)
                    sharedLocations++;

                if (reading.IsMixed)
                    mixedCount++;

                if (reading.IsSignature)
                {
                    signatureCount++;
                    signatureCapacity += reading.Capacity;

                    if (reading.Path == VisitorCapacityPath.RentedLot)
                    {
                        signatureRented++;
                        signatureRentedCapacity += reading.Capacity;
                    }
                    else
                    {
                        signatureOwn++;
                        signatureOwnCapacity += reading.Capacity;
                    }

                    if (!reading.IsMixed && firstForLocation)
                        standaloneSignatureVisitors += reading.Visitors;
                }
                else
                {
                    ordinaryCount++;
                    ordinaryCapacity += reading.Capacity;

                    if (!reading.IsMixed && firstForLocation)
                        standaloneOrdinaryVisitors += reading.Visitors;
                }
            }

            report.AppendLine();
            report.AppendLine(
                $"PROVIDERS: {readings.Count} total | " +
                $"Signature {signatureCount} | ordinary {ordinaryCount}");
            report.AppendLine(
                $"CITY SEATS: {cityCapacity} total | " +
                $"Signature {signatureCapacity} ({Share(signatureCapacity, cityCapacity)}) | " +
                $"ordinary {ordinaryCapacity} ({Share(ordinaryCapacity, cityCapacity)})");
            report.AppendLine(
                $"VISITORS PRESENT (standalone buildings only): " +
                $"Signature {standaloneSignatureVisitors} | " +
                $"ordinary {standaloneOrdinaryVisitors} | " +
                $"mixed-use providers excluded: {mixedCount} | " +
                $"providers sharing a lot, counted once: {sharedLocations}");

            report.AppendLine();
            report.AppendLine("PATH SPLIT - Signature leisure providers");
            report.AppendLine(
                $"  PATH1 rented lot        : {signatureRented} venues | " +
                $"{signatureRentedCapacity} seats | no isolated capacity knob");
            report.AppendLine(
                $"  PATH2 own visit location: {signatureOwn} venues | " +
                $"{signatureOwnCapacity} seats | VisitLocationData.m_Capacity is editable");
            report.AppendLine(
                $"  REACHABLE BY A CAPACITY OPTION: {signatureOwn} of {signatureCount} " +
                $"Signature venues ({Share(signatureOwn, signatureCount)}), holding " +
                $"{signatureOwnCapacity} of {cityCapacity} city seats " +
                $"({Share(signatureOwnCapacity, cityCapacity)})");
        }

        // Why this section exists: m_CapacityPenalty scores occupancy as a
        // SHARE of seats, not free seats. A 180-seat Signature venue one third
        // full scores quieter than a 5-seat mixed-use cafe with 2 visitors, so
        // the big venue keeps winning leisure trips while the small one is
        // penalised. This shows that spread instead of asserting it.
        //
        // Mixed-use rows are reported but must not be trusted as occupancy:
        // LocationVisitor is a buffer on the BUILDING, so a mixed-use lot also
        // counts residents upstairs. They are here to size the group only.
        private void AppendOccupancyDistribution(
            List<VisitorCapacityReading> readings,
            StringBuilder report)
        {
            bool hasCurve = TryGetCrowdingCurve(
                out LeisurePathfindParametersData curve);

            // Upper edge of each bucket, as a share of capacity.
            // Past 100% matters: the hard cap rejects only at
            // m_CapacityHardCapMultiplier (shipped 2.0), so venues between one
            // and two capacities are still candidates, just heavily penalised.
            float[] edges =
            {
                0f, 0.25f, 0.50f, 0.75f, 0.99f, 1.49f, 1.99f, float.MaxValue,
            };
            string[] names =
            {
                "empty    0%", "  1 -  25%", " 26 -  50%", " 51 -  75%",
                " 76 -  99%", "100 - 149%", "150 - 199%", "200%+ (cut)",
            };

            int groups = 3;  // 0 Signature, 1 ordinary standalone, 2 mixed-use
            int[] venues = new int[edges.Length * groups];
            long[] seats = new long[groups];
            long[] present = new long[groups];
            int[] groupVenues = new int[groups];
            int atHardCap = 0;

            HashSet<Entity> counted = new HashSet<Entity>();

            foreach (VisitorCapacityReading reading in readings)
            {
                if (reading.Capacity <= 0)
                    continue;

                // Two providers can share one lot and one LocationVisitor
                // buffer, so occupancy is a property of the location.
                if (!counted.Add(reading.VisitLocation))
                    continue;

                int group = reading.IsMixed ? 2 : (reading.IsSignature ? 0 : 1);
                float occupancy = (float)reading.Visitors / reading.Capacity;

                int bucket = 0;
                while (bucket < edges.Length - 1 && occupancy > edges[bucket])
                    bucket++;

                venues[(bucket * groups) + group]++;
                groupVenues[group]++;
                seats[group] += reading.Capacity;
                present[group] += reading.Visitors;

                if (hasCurve && occupancy >= curve.m_CapacityHardCapMultiplier)
                    atHardCap++;
            }

            report.AppendLine();
            report.AppendLine("OCCUPANCY DISTRIBUTION - venues counted once per lot");

            if (hasCurve)
            {
                report.AppendLine(
                    $"  Crowding curve: empty {F2(curve.m_CapacityPenalty.x)} " +
                    $"-> full {F2(curve.m_CapacityPenalty.y)} | " +
                    $"hard cap rejects at {F2(curve.m_CapacityHardCapMultiplier)} " +
                    $"of capacity | venues at or past it: {atHardCap}");
            }
            else
            {
                report.AppendLine(
                    "  Crowding curve: LeisurePathfindParametersData not loaded.");
            }

            report.AppendLine(
                "  occupancy   | penalty  | Signature | ordinary | mixed-use");

            for (int bucket = 0; bucket < edges.Length; bucket++)
            {
                // Representative occupancy: bucket mid, last bucket at full.
                float low = bucket == 0 ? 0f : edges[bucket - 1];
                float high = bucket == edges.Length - 1 ? 1f : edges[bucket];
                float mid = bucket == 0 ? 0f : (low + high) / 2f;

                string penalty = hasCurve
                    ? F2(curve.GetCapacityPenalty(mid))
                    : "n/a";

                report.AppendLine(
                    $"  {names[bucket]} | {penalty,8} | " +
                    $"{venues[(bucket * groups) + 0],9} | " +
                    $"{venues[(bucket * groups) + 1],8} | " +
                    $"{venues[(bucket * groups) + 2],9}");
            }

            report.AppendLine(
                $"  MEAN FILL (capacity weighted): " +
                $"Signature {Share(present[0], seats[0])} of {seats[0]} seats | " +
                $"ordinary {Share(present[1], seats[1])} of {seats[1]} seats | " +
                $"mixed-use {Share(present[2], seats[2])} of {seats[2]} seats");
            report.AppendLine(
                $"  VENUES: Signature {groupVenues[0]} | " +
                $"ordinary standalone {groupVenues[1]} | " +
                $"mixed-use {groupVenues[2]}");
            report.AppendLine(
                "  NOTE: mixed-use counts residents upstairs in LocationVisitor, " +
                "so treat its fill as an upper bound, not a measurement.");
        }

        private void AppendSignatureVenues(
            List<VisitorCapacityReading> readings,
            StringBuilder report)
        {
            PrefabSystem? prefabs = World.GetExistingSystemManaged<PrefabSystem>();

            report.AppendLine();
            report.AppendLine("SIGNATURE VENUES");

            int listed = 0;
            int skipped = 0;
            foreach (VisitorCapacityReading reading in readings)
            {
                if (!reading.IsSignature)
                    continue;

                if (listed >= MaxListedVenues)
                {
                    skipped++;
                    continue;
                }

                listed++;
                string name = GetPrefabName(prefabs, reading.VisitLocationPrefab);

                // Entity ids, so a venue can be jumped to with a scene
                // explorer. The building is what a player looks for; the
                // provider differs from it on PATH1, where it is the company.
                string ids = reading.Provider == reading.VisitLocation
                    ? $"bldg={reading.VisitLocation.Index}:{reading.VisitLocation.Version}"
                    : $"bldg={reading.VisitLocation.Index}:{reading.VisitLocation.Version} " +
                      $"company={reading.Provider.Index}:{reading.Provider.Version}";

                string head =
                    $"  {name} | {ids} | {reading.Category} | " +
                    $"{reading.LeisureType} | {reading.Resource} | " +
                    $"seats={reading.Capacity} present={reading.Visitors}";

                if (reading.Path == VisitorCapacityPath.RentedLot)
                {
                    report.AppendLine(
                        $"{head} | PATH1 rented | lot={reading.LotX}x{reading.LotZ} " +
                        $"perCell={F2(reading.CapacityPerCell)} " +
                        $"space={F2(reading.SpaceMultiplier)} " +
                        $"mixed={YesNo(reading.IsMixed)} " +
                        $"crowdedIcon={YesNo(reading.CanShowCrowdedIcon)}");
                }
                else
                {
                    report.AppendLine(
                        $"{head} | PATH2 own | prefabCapacity={reading.PrefabCapacity} " +
                        $"queue={reading.QueueCapacity} " +
                        $"crowdedIcon={YesNo(reading.CanShowCrowdedIcon)}");
                }
            }

            if (listed == 0)
                report.AppendLine("  None placed in this city.");

            if (skipped > 0)
                report.AppendLine($"  ... {skipped} more (showing first {MaxListedVenues}).");
        }

        private static void AppendNotes(
            List<VisitorCapacityReading> readings,
            StringBuilder report)
        {
            int zeroCapacity = 0;
            int crowdedCapable = 0;
            foreach (VisitorCapacityReading reading in readings)
            {
                if (!reading.IsSignature ||
                    reading.Path != VisitorCapacityPath.OwnVisitLocation)
                {
                    continue;
                }

                if (reading.Capacity <= 0)
                    zeroCapacity++;
                if (reading.CanShowCrowdedIcon)
                    crowdedCapable++;
            }

            report.AppendLine();
            report.AppendLine(
                "NOTE PATH1: the only per-building term is " +
                "BuildingPropertyData.m_SpaceMultiplier, which also sets staff, " +
                "rent, hotel rooms and parking. Not a capacity knob.");
            report.AppendLine(
                crowdedCapable > 0
                    ? $"NOTE PATH2: {crowdedCapable} venue(s) carry " +
                      "VisitorNotifications, so cutting their capacity can raise " +
                      "a Crowded problem icon."
                    : "NOTE PATH2: no venue carries VisitorNotifications, so a " +
                      "capacity change cannot raise a Crowded problem icon.");

            if (zeroCapacity > 0)
            {
                report.AppendLine(
                    $"CHECK: {zeroCapacity} PATH2 Signature venue(s) report 0 seats - " +
                    "VisitLocationData may be missing on the prefab.");
            }
        }

        private static string GetPrefabName(PrefabSystem? prefabs, Entity prefab)
        {
            if (prefabs != null &&
                prefabs.TryGetPrefab<PrefabBase>(prefab, out PrefabBase prefabBase))
            {
                return prefabBase.name;
            }

            return $"Prefab {prefab.Index}:{prefab.Version}";
        }

        private static string Share(int part, int whole)
        {
            return whole <= 0
                ? "n/a"
                : (100f * part / whole).ToString("F1", CultureInfo.InvariantCulture) + "%";
        }

        // Seat and visitor totals are summed as long, so they need their own
        // overload; int calls still bind to the int version exactly.
        private static string Share(long part, long whole)
        {
            return whole <= 0
                ? "n/a"
                : (100.0 * part / whole).ToString("F1", CultureInfo.InvariantCulture) + "%";
        }

        private static string F2(float value)
        {
            return value.ToString("F2", CultureInfo.InvariantCulture);
        }

        private static string YesNo(bool value)
        {
            return value ? "yes" : "no";
        }
    }
}
