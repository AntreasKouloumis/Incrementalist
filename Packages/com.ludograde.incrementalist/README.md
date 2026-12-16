# Incrementalist for Unity

Runtime package for [Incrementalist](https://github.com/AntreasKouloumis/Incrementalist).

- `ChoreQueue`: the job as a fixed amount of work, processed in bulk with no object per unit.
- `CostCurve`: next cost, bulk cost and max affordable (after Anthony Pecorella's idle game maths).
- `BigNumberFormat`: 1.23K, 45.6M, then scientific notation.
- `OfflineProgress`: capped, reduced work while away.
- `PacingSimulator` and the `ChoreLadder` asset: plays the ladder greedily and reports time to finish, gaps between unlocks and dead stretches.

Install from git: `https://github.com/AntreasKouloumis/Incrementalist.git?path=/Packages/com.ludograde.incrementalist`
