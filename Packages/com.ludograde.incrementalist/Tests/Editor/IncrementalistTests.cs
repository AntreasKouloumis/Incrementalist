using NUnit.Framework;

namespace LudoGrade.Incrementalist.Tests
{
    public sealed class IncrementalistTests
    {
        [Test]
        public void NextCost_GrowsExponentially()
        {
            Assert.AreEqual(4.0 * 1.07 * 1.07, CostCurve.NextCost(4, 1.07, 2), 1e-9);
        }

        [Test]
        public void BulkCost_EqualsTheSumOfSingleCosts()
        {
            double sum = 0;
            for (int i = 0; i < 10; i++)
                sum += CostCurve.NextCost(10, 1.15, 5 + i);

            Assert.AreEqual(sum, CostCurve.BulkCost(10, 1.15, 5, 10), 1e-6);
        }

        [Test]
        public void BulkCost_WithRateOne_IsLinear()
        {
            Assert.AreEqual(30.0, CostCurve.BulkCost(10, 1.0, 3, 3), 1e-9);
        }

        [TestCase(0.0, 0)]
        [TestCase(9.99, 0)]
        [TestCase(10.0, 1)]
        [TestCase(21.5, 2)]
        [TestCase(1000.0, 19)]
        public void MaxAffordable_NeverOverspends(double money, int expected)
        {
            int count = CostCurve.MaxAffordable(10, 1.15, 0, money);

            Assert.AreEqual(expected, count);
            Assert.LessOrEqual(CostCurve.BulkCost(10, 1.15, 0, count), money + 1e-9);
            Assert.Greater(CostCurve.BulkCost(10, 1.15, 0, count + 1), money);
        }

        [TestCase(0.0, "0")]
        [TestCase(7.25, "7.25")]
        [TestCase(999.0, "999")]
        [TestCase(1234.0, "1.23K")]
        [TestCase(45600000.0, "45.6M")]
        [TestCase(999999.0, "1M")]
        [TestCase(-2500.0, "-2.5K")]
        [TestCase(1.5e40, "1.5e40")]
        public void Format_IsShortAndReadable(double value, string expected)
        {
            Assert.AreEqual(expected, BigNumberFormat.Format(value));
        }

        [Test]
        public void Chore_KeepsFractionsBetweenFrames()
        {
            ChoreQueue chore = new(100);
            long done = 0;
            for (int i = 0; i < 10; i++)
                done += chore.Process(0.5, 1.0);

            Assert.AreEqual(5, done);
            Assert.AreEqual(5.0, chore.DoneUnits, 1e-9);
        }

        [Test]
        public void Chore_ProcessesMillionsInOneCall_AndFinishesOnce()
        {
            ChoreQueue chore = new(5_000_000);
            int completed = 0;
            chore.Completed += () => completed++;

            chore.Process(4_000_000, 1);
            chore.Process(4_000_000, 1);
            chore.Process(4_000_000, 1);

            Assert.IsTrue(chore.Finished);
            Assert.AreEqual(5_000_000.0, chore.DoneUnits, 1e-6);
            Assert.AreEqual(1, completed);
        }

        [Test]
        public void Offline_IsCappedAndReduced()
        {
            Assert.AreEqual(10 * 3600 * 0.5, OfflineProgress.Units(10, 20 * 3600, 3600, 0.5), 1e-6);
            Assert.AreEqual(0.0, OfflineProgress.Units(10, -5), 1e-9);
        }

        [Test]
        public void Pacing_FinishesAndRecordsFirstPurchases()
        {
            PacingSimulator simulator = new() { TotalUnits = 200_000, HandUnitsPerSecond = 5, CurrencyPerUnit = 1, DeadStretchSeconds = 120 };
            simulator.Rungs.Add(new RungSpec { Id = "fork", BaseCost = 50, CostRate = 1.15, UnitsPerSecondEach = 3 });
            simulator.Rungs.Add(new RungSpec { Id = "helper", BaseCost = 1000, CostRate = 1.12, UnitsPerSecondEach = 40 });

            PacingResult result = simulator.Run();

            Assert.IsTrue(result.Finished);
            Assert.AreEqual("fork", result.FirstPurchases[0].Id);
            Assert.AreEqual(2, result.FirstPurchases.Count);
            Assert.Greater(result.SecondsToFinish, 0);
        }

        [Test]
        public void Pacing_FlagsADeadStretch()
        {
            PacingSimulator simulator = new() { TotalUnits = 50_000, HandUnitsPerSecond = 1, CurrencyPerUnit = 1, DeadStretchSeconds = 60, MaxSeconds = 100_000 };
            simulator.Rungs.Add(new RungSpec { Id = "far-away", BaseCost = 5000, CostRate = 1.15, UnitsPerSecondEach = 100, MaxOwned = 1 });

            PacingResult result = simulator.Run();

            Assert.IsTrue(result.DeadStretchStarts.Count > 0);
            Assert.Greater(result.LongestGap, 60);
        }
    }
}
