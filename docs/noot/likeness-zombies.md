# Zombie likeness results

The [NOOT] zombie skins (0x10-0x1F) were regenerated with `tools/noot/build-zombies.sh`
(see [batch: zombies](batch-zombies.md)) and checked with the [render check](render-check.md).
`NootZombieSkinTests` runs the same check on every zombie skin in the build output.

All 16 pass. No zombie needed its own generation settings. File names and sounds are unchanged.

## Scores

Black / white / orange, in percent. A pass needs black at least 54.2, white at most 22.0 and
orange at least 3.

| ID | Before | Black / white / orange | After | Black / white / orange |
|---|---|---|---|---|
| 0x10 | PASS | 73.3 / 19.3 / 7.3 | PASS | 72.2 / 14.3 / 13.3 |
| 0x11 | PASS | 72.8 / 19.9 / 7.2 | PASS | 72.2 / 14.4 / 13.3 |
| 0x12 | PASS | 72.8 / 19.7 / 7.4 | PASS | 72.2 / 14.3 / 13.3 |
| 0x13 | PASS | 73.1 / 18.6 / 8.3 | PASS | 72.0 / 14.6 / 13.1 |
| 0x14 | PASS | 73.3 / 19.3 / 7.3 | PASS | 72.2 / 14.3 / 13.3 |
| 0x15 | PASS | 72.8 / 19.9 / 7.2 | PASS | 72.2 / 14.4 / 13.3 |
| 0x16 | PASS | 72.8 / 19.9 / 7.2 | PASS | 72.1 / 14.4 / 13.3 |
| 0x17 | FAIL | 67.3 / 25.1 / 7.4 | PASS | 73.2 / 14.7 / 12.1 |
| 0x18 | PASS | 72.8 / 19.9 / 7.2 | PASS | 72.1 / 14.4 / 13.3 |
| 0x19 | PASS | 73.3 / 19.3 / 7.3 | PASS | 72.2 / 14.3 / 13.3 |
| 0x1A | PASS | 73.3 / 19.3 / 7.3 | PASS | 72.2 / 14.3 / 13.3 |
| 0x1B | PASS | 73.3 / 19.3 / 7.3 | PASS | 72.2 / 14.3 / 13.3 |
| 0x1C | PASS | 73.3 / 19.3 / 7.3 | PASS | 72.2 / 14.3 / 13.3 |
| 0x1D | PASS | 73.3 / 19.3 / 7.3 | PASS | 72.2 / 14.3 / 13.3 |
| 0x1E | PASS | 72.8 / 19.9 / 7.2 | PASS | 72.2 / 14.4 / 13.3 |
| 0x1F | PASS | 72.8 / 19.9 / 7.2 | PASS | 72.2 / 14.4 / 13.3 |

0x17 failed before with too much white (the old, large belly patch). The fitter changes since
then fixed it.

## Renders

### 0x10

| View | Before | After |
|---|---|---|
| Side | ![0x10 side before](../images/noot-likeness-zombies/EM010-side-before.png) | ![0x10 side after](../images/noot-likeness-zombies/EM010-side-after.png) |
| Front | ![0x10 front before](../images/noot-likeness-zombies/EM010-front-before.png) | ![0x10 front after](../images/noot-likeness-zombies/EM010-front-after.png) |

### 0x13

| View | Before | After |
|---|---|---|
| Side | ![0x13 side before](../images/noot-likeness-zombies/EM013-side-before.png) | ![0x13 side after](../images/noot-likeness-zombies/EM013-side-after.png) |
| Front | ![0x13 front before](../images/noot-likeness-zombies/EM013-front-before.png) | ![0x13 front after](../images/noot-likeness-zombies/EM013-front-after.png) |

### 0x17

| View | Before | After |
|---|---|---|
| Side | ![0x17 side before](../images/noot-likeness-zombies/EM017-side-before.png) | ![0x17 side after](../images/noot-likeness-zombies/EM017-side-after.png) |
| Front | ![0x17 front before](../images/noot-likeness-zombies/EM017-front-before.png) | ![0x17 front after](../images/noot-likeness-zombies/EM017-front-after.png) |

## Remaining differences from the dog

Seen in the renders above. They come from the fitter, so they are not changed here.

- The belly patch is a flat rectangle from the front.
- The head and body are joined by a narrow, ragged neck.
- The body is boxier than the dog's, and covers the legs.

The skins have not been tried in the game.
