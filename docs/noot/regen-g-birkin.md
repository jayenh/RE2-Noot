# G and Birkin skin regeneration

The G and Birkin [NOOT] skins, rebuilt for GitHub issue #63 with the boss fitter fixes from #58
([boss fitter](boss-fitter.md)). Only the EMD files changed: the rebuilt TIMs are identical to
the old ones, and the sounds were not touched.

## Rebuilding

`tools/noot/build-bosses.sh` rebuilds every boss. The Tyrants come out identical to the files
from [their regeneration](regen-tyrant.md), so only the G and Birkin EMDs change.

## Results

The posed likeness check ([render check](render-check.md)) needs at least 54.2% black, no more
than 22.0% white and at least 3% orange. The [UV coverage check](uv-coverage.md) needs no
polygon or pixel outside Pingu's.

| ID | Skin | Black / white / orange | Likeness | Polygons outside | Other pixel areas | Coverage |
|---|---|---|---|---|---|---|
| 0x27 | G Embryo | 66.8 / 10.7 / 22.3 | pass | 0 of 1430 | 0 | pass |
| 0x28 | G Adult | 80.1 / 11.6 / 8.1 | pass | 0 of 1816 | 0 | pass |
| 0x30 | Birkin 1 | 73.8 / 13.3 / 12.7 | pass | 0 of 1674 | 0 | pass |
| 0x31 | Birkin 2 | 73.5 / 12.5 / 13.8 | pass | 0 of 1650 | 0 | pass |
| 0x32 | Birkin 3 | - | no skin | - | - | [known gap](known-gaps.md) |
| 0x33 | Birkin 4 | 78.2 / 9.4 / 12.2 | pass | 0 of 2024 | 0 | pass |
| 0x34 | Birkin 5 | 83.4 / 2.9 / 13.4 | pass | 0 of 1964 | 0 | pass |
| 0x36 | G5 | 77.6 / 3.4 / 18.7 | pass | 0 of 1676 | 0 | pass |
| 0x37 | G5 Tentacle | 95.6 / 0.3 / 4.0 | pass | 0 of 1392 | 0 | pass |

For comparison, the Pingu dog (EM020) is 69.2 / 12.0 / 18.5.

### G5 morph stages

```
dotnet run --project tools/NootRender -- --skin "Noot Files/DATAPACKS/NootEdition/data/re2/emd/[NOOT] Pingu G5" --out <directory> --morph 2
```

| Stage | Frame | Black / white / orange | Likeness |
|---|---|---|---|
| 0 | 0 | 82.0 / 3.2 / 14.5 | pass |
| 1 | 44 | 82.9 / 2.3 / 14.5 | pass |
| 2 | 89 | 82.0 / 3.2 / 14.5 | pass |
| 3 | 134 | 82.0 / 3.2 / 14.5 | pass |
| 4 | 179 | 82.0 / 3.2 / 14.5 | pass |

The coverage check reads every mesh part, including the one swapped in for the morph.

## Renders

A posed frame, as picked by the render check.

| Skin | Side | Front |
|---|---|---|
| G Embryo | ![G Embryo side](renders/bosses/g-embryo-side.png) | ![G Embryo front](renders/bosses/g-embryo-front.png) |
| G Adult | ![G Adult side](renders/bosses/g-adult-side.png) | ![G Adult front](renders/bosses/g-adult-front.png) |
| Birkin 1 | ![Birkin 1 side](renders/bosses/birkin1-side.png) | ![Birkin 1 front](renders/bosses/birkin1-front.png) |
| Birkin 2 | ![Birkin 2 side](renders/bosses/birkin2-side.png) | ![Birkin 2 front](renders/bosses/birkin2-front.png) |
| Birkin 4 | ![Birkin 4 side](renders/bosses/birkin4-side.png) | ![Birkin 4 front](renders/bosses/birkin4-front.png) |
| Birkin 5 | ![Birkin 5 side](renders/bosses/birkin5-side.png) | ![Birkin 5 front](renders/bosses/birkin5-front.png) |
| G5 | ![G5 side](renders/bosses/g5-side.png) | ![G5 front](renders/bosses/g5-front.png) |
| G5 Tentacle | ![G5 Tentacle side](renders/bosses/g5-tentacle-side.png) | ![G5 Tentacle front](renders/bosses/g5-tentacle-front.png) |
| G5 morph 0 | ![G5 morph 0 side](renders/bosses/g5-morph0-side.png) | ![G5 morph 0 front](renders/bosses/g5-morph0-front.png) |
| G5 morph 1 | ![G5 morph 1 side](renders/bosses/g5-morph1-side.png) | ![G5 morph 1 front](renders/bosses/g5-morph1-front.png) |
| G5 morph 2 | ![G5 morph 2 side](renders/bosses/g5-morph2-side.png) | ![G5 morph 2 front](renders/bosses/g5-morph2-front.png) |
| G5 morph 3 | ![G5 morph 3 side](renders/bosses/g5-morph3-side.png) | ![G5 morph 3 front](renders/bosses/g5-morph3-front.png) |
| G5 morph 4 | ![G5 morph 4 side](renders/bosses/g5-morph4-side.png) | ![G5 morph 4 front](renders/bosses/g5-morph4-front.png) |

## Still different from the dog

Both checks pass, but by eye the following remain. Fixing them needs fitter changes, which are
outside this task.

- **G Embryo:** the pose is tilted, and a wing crosses the belly patch.
- **G Adult:** a long thin tail trails behind, and the arms are ragged.
- **Birkin 1, 2 and 4:** the belly patch is hard to see from the side. Birkin 4's extra arms
  show as black spikes.
- **Birkin 5:** the belly is mostly hidden, and the limbs are ragged black pieces.
- **G5:** he lies flat, and in morph stage 1 the belly cannot be seen from the front.
- **G5 Tentacle:** almost all black, with a small Pingu at the tip.

The skins have not been tried in the game. The G and Birkin figures in
[boss likeness](likeness-bosses.md) and [UV coverage](uv-coverage.md) are from earlier files.
