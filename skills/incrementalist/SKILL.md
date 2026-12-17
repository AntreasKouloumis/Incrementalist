---
name: incrementalist
description: Turns one enormous, tedious task (find the needle, dig the hole, sort the pile, count the stars) into an incremental game, from doing it by hand to full automation, with cost curves, unlock points and a pacing check for dead stretches, plus Unity scaffolding. Use when the user wants an idle, incremental or clicker game, or wants to turn a chore or a "simulator" idea into one.
---

# Incrementalist

Take one huge, boring job and design the game where the player starts doing it by hand and ends watching a machine race through it. The joy is in the climb: each new tool, bulk action and helper changes how the job is done. Check the pacing with a simulation before anyone builds it.

## What you need

- **The chore.** The user's idea: what is the job, what is one unit of work, and what does finishing look like?
- **Target play time.** One sitting, an evening, a week of check-ins. Default: about two hours to finish, active play, if the user does not say.
- **Platform.** Idle on mobile, active on PC, or both.

## Step 1: Find the chore

State the job in one sentence and name the unit of work (one piece of hay, one shovel of dirt, one sorted item). Decide what finishing means: a hidden target found, a quota met, a pile cleared. If finding something is the goal, decide how luck and progress combine, so the ending comes from the ladder and not from a lucky first click.

Check the idea against the clones rule in [references/chore-ladder.md](references/chore-ladder.md): the chore, its presentation and every name must be the user's own, not another game's.

## Step 2: Size the task

Pick the total work (for example five million units) and the base rate by hand (units per click, clicks per second). Work out how long the job would take by hand alone: it should be absurd, since the gap between that and the target play time is what the ladder covers.

## Step 3: Design the ladder

Follow [references/chore-ladder.md](references/chore-ladder.md): by hand, better tool, bulk action, helper, full automation, factory (optional), finish. For each rung give:

- what changes about how the work is done (a new verb, not only a bigger number);
- its throughput in units per second;
- its base cost, cost growth rate and the multipliers that upgrade it;
- what the player sees: the pile visibly shrinking at every rung.

## Step 4: Set the unlock points

Use [references/curves.md](references/curves.md): exponential costs, polynomial throughput, multipliers as steps. Each rung should unlock when the previous one starts to feel slow. Write the ladder as a table: rung, unlock cost, unlock time in the simulation, throughput before and after.

## Step 5: Run the pacing check

Run the simulation in curves.md, with the package's `PacingSimulator` if Unity is available, or step through the same logic yourself with the numbers. Report the time to finish, every gap between unlocks, and any dead stretch over the limit (default 5 minutes, or a tenth of the target play time for long games) or rushed stretch. Fix them and run it again until the time to finish is within 15% of the target and there are no dead stretches.

## Step 6: Hand off

1. Write the design doc: the chore and its size, the ladder table, the curves, the pacing result with the gaps listed, and the naming check.
2. Offer Unity scaffolding with the Incrementalist package (`https://github.com/AntreasKouloumis/Incrementalist.git?path=/Packages/com.ludograde.incrementalist`, after asking): a `ChoreQueue` for the work, `CostCurve` for prices, `BigNumberFormat` for display, `OfflineProgress` if it is idle, `IncrementalSave` with `SaveFile` for saving (save on pause and quit, and on a timer), and the `PacingSimulator` setup used for the check.
3. If the WaterCrack skill is installed, hand it the design with the intended behaviours (climb the ladder, use each new rung, come back to finish) for the incentive check. Watch for a rung that makes the previous one pointless too early, or an exploit that skips the ladder.

## Limits

- The simulator plays greedily and perfectly. Real players are slower: treat its time to finish as a lower bound, and playtest.
- One chore per game. A game of many chores is a different design.
