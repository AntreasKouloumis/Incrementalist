# Changelog

## Unreleased

- Agent skill (SKILL.md): finds the chore, sizes the task, designs the ladder, sets the unlock points, runs the pacing check and hands off to WaterCrack.
- References: the chore ladder and the clones rule, and the cost, throughput and pacing curves after Anthony Pecorella's maths of idle games.
- Unity runtime package: ChoreQueue, CostCurve, BigNumberFormat, OfflineProgress, PacingSimulator and the ChoreLadder asset, with Edit Mode tests for the cost formulas, bulk processing, offline progress and pacing.
- Claude Code plugin wrapper with the /incrementalist command.
- Saving: IncrementalSave, a JSON codec and SaveFile, which writes through a temporary file, keeps the last good save as a backup and ignores a clock set backwards for offline progress.
