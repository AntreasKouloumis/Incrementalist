<p align="center"><img src=".github/icon.png" width="96" alt="Incrementalist"></p>

# Incrementalist

Turns a huge chore into an incremental, from doing it by hand to full automation.

**Number go up.** Part of [LudoGrade](https://github.com/AntreasKouloumis/LudoGrade).

## What it does

- Takes one enormous, tedious job (find the needle, dig the hole, sort the pile) and sizes it.
- Designs the ladder: by hand, better tool, bulk action, helper, full automation, factory, finish. Each rung changes how the work is done, not only how fast.
- Sets the curves: exponential costs, polynomial throughput, multipliers as steps, after Anthony Pecorella's maths of idle games.
- Runs a pacing check that simulates a full playthrough and flags dead stretches where nothing new can be bought.
- Scaffolds it in Unity with the Incrementalist package.

## Install

**Agent skill.** In the open [Agent Skills](https://agentskills.io) format, so it runs in Claude Code, Codex, Cursor, GitHub Copilot and other agents that read SKILL.md files. Copy `skills/incrementalist` into your agent's skills folder (for Claude Code: `.claude/skills/`), or:

```
npx skills add AntreasKouloumis/Incrementalist
```

**Unity package (optional).** Chore queue, cost curves, big numbers, offline progress and the pacing simulator. In Unity, **Window > Package Manager > + > Install package from git URL...**:

```
https://github.com/AntreasKouloumis/Incrementalist.git?path=/Packages/com.ludograde.incrementalist
```

Requires Unity 6.0 or newer.

## Use

Describe the chore to your agent, or run `/incrementalist` in Claude Code. You get a design doc with the ladder table, the curves and the pacing result, and optional Unity scaffolding. In Unity, a `ChoreLadder` asset runs the same pacing check from its context menu.

## Sources

- [Anthony Pecorella: The Math of Idle Games, Parts I to III](https://gamedeveloper.com/design/the-math-of-idle-games-part-i)
- [Wired: Universal Paperclips and the way the world ends (2017)](https://www.wired.com/story/the-way-the-world-ends-not-with-a-bang-but-a-paperclip/)
- [Find The Needle on Steam](https://store.steampowered.com/app/5160800/)

## Status

In development. Skill, references and package are in place; one chore game built end to end from the tool's output comes next.

## License

MIT. See [LICENSE](LICENSE).
