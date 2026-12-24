# Creature skin likeness results

The `[NOOT]` skins of the non-boss creatures, regenerated with `tools/noot/build-creatures.sh`
and scored with the [render check](render-check.md). Folder names, file names and sounds are
unchanged. `NootCreatureSkinTests` checks that every one of them passes.

| ID | Name | Before | Black | White | Orange | After |
|---|---|---|---|---|---|---|
| 0x20 | Dog | Pass | 69.2% | 12.0% | 18.5% | Pass |
| 0x21 | Crow | Fail: orange | 92.0% | 4.1% | 3.8% | Pass |
| 0x22 | Licker red | Pass | 71.0% | 7.7% | 21.0% | Pass |
| 0x23 | Alligator | Fail: white | 89.2% | 4.9% | 5.4% | Pass |
| 0x24 | Licker grey | Pass | 80.7% | 3.8% | 15.3% | Pass |
| 0x25 | Spider | Fail: white, orange | 70.0% | 6.6% | 23.4% | Pass |
| 0x2D | Zombie arms | Fail: white, orange | 90.4% | 5.6% | 4.0% | Pass |
| 0x2E | Ivy | Fail: orange | 67.3% | 3.5% | 29.2% | Pass |
| 0x2F | Vines | Fail: white | 73.3% | 13.1% | 13.3% | Pass |
| 0x39 | Ivy purple | Fail: orange | 67.3% | 3.5% | 29.2% | Pass |
| 0x3A | Giant moth | Pass | 89.6% | 6.0% | 4.1% | Pass |

Baby spider, cockroach and maggots have no reference model: see [known gaps](known-gaps.md).

## Causes of failures

- **All but the crow.** The committed files predated the fitter's changes to texture, scale
  and colours. Regenerating them was enough.
- **Crow.** Still failed after regenerating (orange 2.4%). It is 235 units tall with a 1079
  wingspan, so Pingu, scaled to its height, has a small beak beside long black wings, and it
  has no legs to carry feet. Its build step now uses a copy of the Pingu dog with the beak
  1.2 times as large (`tools/noot/enlarge-beak.py`, which needs Python). The fitter, the
  crow's height and its texture are not changed.

## Posed renders

The dog is a copy of the original Pingu dog, so it looks the same before and after.

![Dog before and after](../images/noot-likeness-creatures/dog.png)

![Red licker before and after](../images/noot-likeness-creatures/licker.png)

![Crow before and after](../images/noot-likeness-creatures/crow.png)

![Spider before and after](../images/noot-likeness-creatures/spider.png)

## What the score does not show

- **Ivy.** The head is on the upper bone when unposed, but the animation bends it forward and
  down, where the large feet mostly hide it. Changing that needs a fitter change.
- **Alligator.** Gaps show between the head, body and tail in the side view.
- None of the skins has been tried in the game.
