// <copyright file="SignatureVisitorCapacitySystem.Sampling.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/SignatureVisitorCapacitySystem.Sampling.cs
// Hourly read-only occupancy sample, for long measurement runs. Writes nothing.

// Debug builds only: this is the one diagnostic that keeps logging once
// started, so a player must not switch it on by accident in a release build.
#if DEBUG
namespace UniqueBuildings
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using CS2Shared.RiverMochi;
    using Game.Prefabs;
    using Game.Simulation;
    using Unity.Entities;

    public sealed partial class SignatureVisitorCapacitySystem
    {
        // One press of the report button is a single instant. Occupancy is not
        // static: LocationVisitor counts peak in the evening and decay
        // overnight, and m_BreakEvenOccupancy is defined as a whole-day mean.
        // So a long run needs a time series, not a snapshot. Capacity itself
        // never moves, which is why only the occupancy terms are sampled here.
        private bool m_HourlySampling;
        private int m_LastSampledHour = -1;
        private int m_SampleCount;
        private TimeSystem? m_TimeSystem;

        /// <summary>
        /// Turns the hourly sample on or off. Off also parks the system, so a
        /// player who never opens the Debug tab pays nothing for it.
        /// </summary>
        internal void SetHourlySampling(bool enabled)
        {
            m_HourlySampling = enabled;
            m_LastSampledHour = -1;

            if (enabled)
            {
                m_SampleCount = 0;
                Enabled = true;
                LogUtils.Info(
                    $"{Mod.ModTag} [RSB-SAMPLE] hourly visitor sampling ON. " +
                    "One line per in-game hour. Read-only.");
                LogUtils.Info(
                    $"{Mod.ModTag} [RSB-SAMPLE] hour,sigVenues,sigSeats,sigPresent," +
                    "ordVenues,ordSeats,ordPresent,mixVenues,mixSeats,mixPresent," +
                    "atHardCap");
            }
            else
            {
                Enabled = false;
                LogUtils.Info(
                    $"{Mod.ModTag} [RSB-SAMPLE] hourly visitor sampling OFF after " +
                    $"{m_SampleCount} sample(s).");
            }
        }

        private void SampleIfHourChanged()
        {
            m_TimeSystem ??= World.GetExistingSystemManaged<TimeSystem>();
            if (m_TimeSystem == null)
                return;

            int hour = m_TimeSystem.GetCurrentDateTime().Hour;
            if (hour == m_LastSampledHour)
                return;

            m_LastSampledHour = hour;

            List<VisitorCapacityReading> readings = new();
            if (!TryBuildReadings(readings, out _, out _) || readings.Count == 0)
                return;

            // Groups: 0 Signature, 1 ordinary standalone, 2 mixed-use.
            int[] venues = new int[3];
            long[] seats = new long[3];
            long[] present = new long[3];
            int atHardCap = 0;

            bool hasCurve = TryGetCrowdingCurve(
                out LeisurePathfindParametersData curve);

            // Two providers can share one lot and one LocationVisitor buffer,
            // so a location is counted once or its visitors are double counted.
            HashSet<Entity> counted = new HashSet<Entity>();

            foreach (VisitorCapacityReading reading in readings)
            {
                if (reading.Capacity <= 0 || !counted.Add(reading.VisitLocation))
                    continue;

                int group = reading.IsMixed ? 2 : (reading.IsSignature ? 0 : 1);
                venues[group]++;
                seats[group] += reading.Capacity;
                present[group] += reading.Visitors;

                float occupancy = (float)reading.Visitors / reading.Capacity;
                if (hasCurve && occupancy >= curve.m_CapacityHardCapMultiplier)
                    atHardCap++;
            }

            m_SampleCount++;

            StringBuilder line = new();
            line.Append(Mod.ModTag).Append(" [RSB-SAMPLE] ");
            line.Append(hour.ToString("D2", CultureInfo.InvariantCulture)).Append(',');
            for (int group = 0; group < 3; group++)
            {
                line.Append(venues[group]).Append(',')
                    .Append(seats[group]).Append(',')
                    .Append(present[group]).Append(',');
            }

            line.Append(atHardCap);
            LogUtils.Info(line.ToString());
        }
    }
}
#endif
