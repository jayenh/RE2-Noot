# Noot boss likeness

Results of the render check (`render-check.md`) for the boss skins, regenerated with
`tools/noot/build-bosses.sh` using the fitter as described in `fitter.md`. All pass with the
default settings, so no boss has settings of its own.

## Results

Shares of black, white and orange. A pass needs at least 54.2% black, no more than 22.0% white
and at least 3% orange.

| ID | Skin | Before: black / white / orange | Before | After: black / white / orange | After |
|---|---|---|---|---|---|
| 0x27 | G Embryo | 70.2 / 2.4 / 27.5 | pass | 73.3 / 0.0 / 26.7 | pass |
| 0x28 | G Adult | 57.4 / 40.9 / 1.6 | **fail** | 78.0 / 13.6 / 8.1 | pass |
| 0x2A | Tyrant 1 | 78.9 / 11.5 / 9.3 | pass | 78.3 / 6.2 / 15.3 | pass |
| 0x2B | Tyrant 2 | 85.3 / 5.6 / 9.1 | pass | 76.0 / 5.9 / 18.0 | pass |
| 0x2C | Tyrant 3 | 77.4 / 17.6 / 4.8 | pass | 73.5 / 17.5 / 8.8 | pass |
| 0x30 | Birkin 1 | 84.5 / 13.9 / 1.4 | **fail** | 81.8 / 11.6 / 6.5 | pass |
| 0x31 | Birkin 2 | 62.2 / 36.7 / 1.1 | **fail** | 78.0 / 14.9 / 6.9 | pass |
| 0x33 | Birkin 4 | 68.1 / 28.1 / 3.8 | **fail** | 76.8 / 13.2 / 9.8 | pass |
| 0x34 | Birkin 5 | 77.5 / 13.1 / 9.3 | pass | 67.3 / 3.9 / 28.8 | pass |
| 0x36 | G5 | 68.6 / 12.3 / 18.8 | pass | 77.5 / 3.4 / 18.8 | pass |
| 0x37 | G5 Tentacle | 61.0 / 23.7 / 15.2 | **fail** | 75.3 / 6.7 / 17.7 | pass |

0x32 (Birkin 3) has no reference model and no skin; see `known-gaps.md`.

The failures were in skins generated before the fitter changes: a large white belly (G Adult,
Birkin 2 and 4, G5 Tentacle) and small or hidden feet (G Adult, Birkin 1 and 2). The improved
fitter's smaller belly patch and large feet fix them.

## Before and after

Side and front views.

| Skin | Before | After |
|---|---|---|
| Tyrant 1 | ![Tyrant 1 before](../images/noot-bosses/tyrant1-before.png) | ![Tyrant 1 after](../images/noot-bosses/tyrant1-after.png) |
| G Adult | ![G Adult before](../images/noot-bosses/g-adult-before.png) | ![G Adult after](../images/noot-bosses/g-adult-after.png) |
| G5 | ![G5 before](../images/noot-bosses/g5-before.png) | ![G5 after](../images/noot-bosses/g5-after.png) |

## G5 morph

```
dotnet run --project tools/NootRender -- --skin "Noot Files/DATAPACKS/NootEdition/data/re2/emd/[NOOT] Pingu G5" --out <directory> --morph 2
```

This renders mesh part 2 in place of the body in each of the five morph sets, each at a
different animation frame (0, 44, 89, 134 and 179 of animation 1). All pass, and nothing is
white or detached:

![G5 in the five morph sets, side and front](../images/noot-bosses/g5-morph.png)

The morph moves only the first 635 vertices of part 2, which Pingu does not use, so he does not
change shape with it. EMD files do not name their animations, so which frames the game shows
during the morph is not known.

## Where the likeness is still weak

The check counts colours only, and these still differ from the dog:

- **Tyrants and Birkin 1 and 2:** the large feet sit under a long body with no visible legs,
  and the belly patch is split or notched by the legs behind it.
- **Tyrant 3:** there are gaps between the head, body and feet.
- **G Embryo:** the posed frame shows the pieces tumbled, much as before.
- **G Adult:** from the side there is a gap between the head and the body.
- **Birkin 5:** from the front the body hides most of the head.
- **G5:** the eyes look squashed in the morph renders, as that part has less detail.

Fixing these needs fitter changes. None of the skins has been tried in the game.
