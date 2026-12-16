using System.Collections.Generic;
using UnityEngine;

namespace LudoGrade.Incrementalist
{
    /// <summary>
    /// The whole ladder as one asset: the chore's size, the hand rate, the currency per unit and every rung. Right-click the
    /// component header (or the asset's context menu) and pick "Run pacing check" to log the simulated pacing.
    /// </summary>
    [CreateAssetMenu(fileName = "ChoreLadder", menuName = "LudoGrade/Incrementalist/Chore Ladder")]
    public sealed class ChoreLadder : ScriptableObject
    {
        public double TotalUnits = 5_000_000;
        public double HandUnitsPerSecond = 3;
        public double CurrencyPerUnit = 1;
        [Tooltip("Gaps with nothing new to buy longer than this many seconds are reported as dead stretches.")]
        public double DeadStretchSeconds = 300;
        public List<RungSpec> Rungs = new();

        public PacingSimulator CreateSimulator()
        {
            PacingSimulator simulator = new()
            {
                TotalUnits = TotalUnits,
                HandUnitsPerSecond = HandUnitsPerSecond,
                CurrencyPerUnit = CurrencyPerUnit,
                DeadStretchSeconds = DeadStretchSeconds,
            };

            simulator.Rungs.AddRange(Rungs);
            return simulator;
        }

        [ContextMenu("Run pacing check")]
        public void LogPacingCheck()
        {
            PacingResult result = CreateSimulator().Run();
            Debug.Log($"[Incrementalist] {name}: finished {result.Finished} in {result.SecondsToFinish / 60.0:F1} min, longest gap {result.LongestGap:F0} s, {result.DeadStretchStarts.Count} dead stretch(es).");

            foreach (PacingEvent purchase in result.FirstPurchases)
                Debug.Log($"[Incrementalist]   {purchase.Id} first bought at {purchase.Seconds / 60.0:F1} min");
        }
    }
}
