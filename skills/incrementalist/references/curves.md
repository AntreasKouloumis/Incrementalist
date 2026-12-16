# Curves and pacing

The numbers that make a chore game feel fast without finishing too soon. Anthony Pecorella, producer of AdVenture Capitalist, describes idle games as a seesaw between production and cost: early on production outruns costs, later costs become prohibitive, and the next upgrade or tier tips it back.

## cost-growth

- **Formula:** the price of the next unit of a tool or helper is `base x rate^owned`. Rates sit a little above 1: Pecorella's example is AdVenture Capitalist's first business, at 1.07, and Part II uses 1.1.
- **Bulk buys:** buying `n` at once costs `base x rate^owned x (rate^n - 1) / (rate - 1)`, and the most a player can afford with `money` is `floor(log(money x (rate - 1) / (base x rate^owned) + 1) / log(rate))`. These are Pecorella's formulas; they hold only for plain exponential costs, with no shifting costs or exponents. The package's `CostCurve` implements both.

## throughput-growth

- Production should grow linearly or polynomially with what the player owns, while cost grows exponentially. That gap is what makes each purchase feel like a step and keeps the next one out of reach for a while.
- Multipliers (an upgrade that doubles a tool) are the steps that tip the seesaw back. Space them so they arrive when cost growth has caught up.

## size-the-task

- The chore has a fixed size (five million pieces of hay). Work out the total time to finish by simulating the player's best path through the ladder, not by guessing.
- Target a total play time first (one evening, a weekend), then tune the task size and the curves until the simulation hits it.

## pacing-check

Run the package's `PacingSimulator` with the ladder and the curves. It buys greedily, the way an engaged player would, and reports:

- **Time to finish.** Compare to the target.
- **Time between unlocks.** Each gap between new rungs or upgrades.
- **Dead stretches.** Gaps longer than a set limit (default 5 minutes for a short game) where nothing new can be bought. Each one is a place players quit. Universal Paperclips, for all its success, had points where many players got stuck; its designer called that a flaw in the game's design.
- **Rushed stretches.** Unlocks that come so fast the player cannot use one before the next.

Fix a dead stretch by lowering the next price, adding a smaller upgrade in the gap, or raising throughput before it. Fix a rushed stretch by merging rungs.

## prestige (optional)

Pecorella's Part III covers prestige: resetting for a permanent bonus. A single chore with a clear finish usually does not need it. Use it only if the user wants a game with no end.

## Sources

- [Anthony Pecorella: The Math of Idle Games, Part I](https://gamedeveloper.com/design/the-math-of-idle-games-part-i)
- [Anthony Pecorella: The Math of Idle Games, Part II](https://gamedeveloper.com/disciplines/the-math-of-idle-games-part-ii)
- [Anthony Pecorella: The Math of Idle Games, Part III](https://gamedeveloper.com/design/the-math-of-idle-games-part-iii)
- [Anthony Pecorella: Quest for Progress slides, with links to his balancing spreadsheets](https://www.slideshare.net/slideshow/quest-for-progress-gdc-europe-2016/65405507)
- [Wired: Universal Paperclips and the way the world ends (2017)](https://www.wired.com/story/the-way-the-world-ends-not-with-a-bang-but-a-paperclip/)
