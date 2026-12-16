using System;

namespace LudoGrade.Incrementalist
{
    /// <summary>
    /// Exponential prices: the next unit costs baseCost x rate^owned. Bulk and max-affordable formulas from Anthony
    /// Pecorella's "The Math of Idle Games, Part I"; they hold for plain exponential costs only.
    /// </summary>
    public static class CostCurve
    {
        public static double NextCost(double baseCost, double rate, int owned) => baseCost * Math.Pow(rate, owned);

        /// <summary>The price of buying count more at once.</summary>
        public static double BulkCost(double baseCost, double rate, int owned, int count)
        {
            if (count <= 0)
                return 0.0;

            if (Math.Abs(rate - 1.0) < 1e-12)
                return baseCost * count;

            return baseCost * Math.Pow(rate, owned) * (Math.Pow(rate, count) - 1.0) / (rate - 1.0);
        }

        /// <summary>How many more the player can afford with money.</summary>
        public static int MaxAffordable(double baseCost, double rate, int owned, double money)
        {
            if (money <= 0.0 || baseCost <= 0.0)
                return 0;

            if (Math.Abs(rate - 1.0) < 1e-12)
                return (int)Math.Min(int.MaxValue, Math.Floor(money / baseCost));

            double next = baseCost * Math.Pow(rate, owned);
            double count = Math.Floor(Math.Log(money * (rate - 1.0) / next + 1.0) / Math.Log(rate));
            int result = (int)Math.Max(0.0, Math.Min(int.MaxValue, count));

            // Guard against floating point landing one over.
            while (result > 0 && BulkCost(baseCost, rate, owned, result) > money * (1.0 + 1e-12))
                result--;

            return result;
        }
    }
}
