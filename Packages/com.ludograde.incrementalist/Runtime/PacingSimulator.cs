using System;
using System.Collections.Generic;

namespace LudoGrade.Incrementalist
{
    /// <summary>One rung of the ladder, as numbers: a tool, a bulk action, a helper or a machine.</summary>
    [Serializable]
    public sealed class RungSpec
    {
        public string Id = "rung";
        public double BaseCost = 10;
        public double CostRate = 1.15;

        /// <summary>Units per second added by each one owned.</summary>
        public double UnitsPerSecondEach = 1;

        /// <summary>How many the player can own (1 for a one-off upgrade).</summary>
        public int MaxOwned = 1000;

        /// <summary>Progress (0 to 1) before this rung is offered at all.</summary>
        public double UnlockAtProgress;
    }

    public sealed class PacingEvent
    {
        public string Id = string.Empty;
        public double Seconds;
    }

    public sealed class PacingResult
    {
        public bool Finished;
        public double SecondsToFinish;
        public readonly List<PacingEvent> FirstPurchases = new();
        public readonly List<double> GapsBetweenNewThings = new();
        public readonly List<double> DeadStretchStarts = new();
        public double LongestGap;
    }

    /// <summary>
    /// Plays a chore game greedily, the way an engaged player would: work by hand, earn currency per unit, and buy the
    /// affordable item with the best throughput per price as soon as possible. Reports the time to finish, the gaps between
    /// first purchases and the dead stretches. A perfect player: treat its times as lower bounds.
    /// </summary>
    public sealed class PacingSimulator
    {
        public double TotalUnits = 1_000_000;
        public double HandUnitsPerSecond = 2;
        public double CurrencyPerUnit = 1;
        public double StepSeconds = 1;
        public double MaxSeconds = 24 * 3600;
        public double DeadStretchSeconds = 300;
        public readonly List<RungSpec> Rungs = new();

        public PacingResult Run()
        {
            PacingResult result = new();
            ChoreQueue chore = new(TotalUnits);
            int[] owned = new int[Rungs.Count];
            double money = 0;
            double time = 0;
            double lastNewThing = 0;

            while (!chore.Finished && time < MaxSeconds)
            {
                double rate = HandUnitsPerSecond;
                for (int i = 0; i < Rungs.Count; i++)
                    rate += owned[i] * Rungs[i].UnitsPerSecondEach;

                long done = chore.Process(rate, StepSeconds);
                money += done * CurrencyPerUnit;
                time += StepSeconds;

                while (TryBuyBest(chore.Progress, owned, ref money, out int bought))
                {
                    if (owned[bought] != 1)
                        continue;

                    double gap = time - lastNewThing;
                    result.GapsBetweenNewThings.Add(gap);
                    if (gap > DeadStretchSeconds)
                        result.DeadStretchStarts.Add(lastNewThing);

                    result.LongestGap = Math.Max(result.LongestGap, gap);
                    result.FirstPurchases.Add(new PacingEvent { Id = Rungs[bought].Id, Seconds = time });
                    lastNewThing = time;
                }
            }

            double finalGap = time - lastNewThing;
            if (finalGap > DeadStretchSeconds)
                result.DeadStretchStarts.Add(lastNewThing);

            result.LongestGap = Math.Max(result.LongestGap, finalGap);
            result.Finished = chore.Finished;
            result.SecondsToFinish = time;
            return result;
        }

        private bool TryBuyBest(double progress, int[] owned, ref double money, out int bought)
        {
            bought = -1;
            double bestValue = 0;

            for (int i = 0; i < Rungs.Count; i++)
            {
                RungSpec rung = Rungs[i];
                if (progress < rung.UnlockAtProgress || owned[i] >= rung.MaxOwned)
                    continue;

                double cost = CostCurve.NextCost(rung.BaseCost, rung.CostRate, owned[i]);
                if (cost > money || cost <= 0)
                    continue;

                double value = rung.UnitsPerSecondEach / cost;
                if (value > bestValue)
                {
                    bestValue = value;
                    bought = i;
                }
            }

            if (bought < 0)
                return false;

            money -= CostCurve.NextCost(Rungs[bought].BaseCost, Rungs[bought].CostRate, owned[bought]);
            owned[bought]++;
            return true;
        }
    }
}
