using System;

namespace LudoGrade.Incrementalist
{
    /// <summary>
    /// The job itself: a fixed amount of work processed in bulk, thousands or millions of units per frame, with no object
    /// per unit. Keeps the fraction left over between frames so slow rates still add up exactly.
    /// </summary>
    public sealed class ChoreQueue
    {
        private double _carry;

        public ChoreQueue(double totalUnits)
        {
            if (totalUnits <= 0)
                throw new ArgumentOutOfRangeException(nameof(totalUnits), "A chore needs some work.");

            TotalUnits = totalUnits;
        }

        public double TotalUnits { get; }
        public double DoneUnits { get; private set; }
        public double RemainingUnits => TotalUnits - DoneUnits;
        public double Progress => DoneUnits / TotalUnits;
        public bool Finished => DoneUnits >= TotalUnits;

        /// <summary>Raised once, when the last unit is done.</summary>
        public event Action Completed;

        /// <summary>Processes rate x seconds of work and returns the whole units done this call.</summary>
        public long Process(double unitsPerSecond, double seconds)
        {
            if (unitsPerSecond <= 0 || seconds <= 0)
                return 0;

            return Add(unitsPerSecond * seconds);
        }

        /// <summary>Adds work directly, for clicks and bulk actions. Returns the whole units done.</summary>
        public long Add(double units)
        {
            if (Finished || units <= 0)
                return 0;

            double total = _carry + units;
            double whole = Math.Floor(total);
            _carry = total - whole;

            double applied = Math.Min(whole, RemainingUnits);
            DoneUnits += applied;

            if (Finished)
            {
                _carry = 0;
                Completed?.Invoke();
            }

            return (long)applied;
        }

        /// <summary>Restores saved progress.</summary>
        public void Restore(double doneUnits) => DoneUnits = Math.Max(0, Math.Min(TotalUnits, doneUnits));
    }

    /// <summary>Work done while the game was closed, at a reduced efficiency and up to a cap, as idle games usually do.</summary>
    public static class OfflineProgress
    {
        public static double Units(double unitsPerSecond, double secondsAway, double maxSeconds = 8 * 3600, double efficiency = 0.5)
        {
            if (unitsPerSecond <= 0 || secondsAway <= 0)
                return 0.0;

            double seconds = Math.Min(secondsAway, Math.Max(0, maxSeconds));
            return unitsPerSecond * seconds * Math.Max(0, Math.Min(1, efficiency));
        }
    }
}
