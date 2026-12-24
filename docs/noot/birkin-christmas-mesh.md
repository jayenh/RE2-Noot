# Birkin Christmas-mesh fallback

The `[NOOT]` Birkin forms no longer use fitted Pingu meshes. Each one uses the unchanged Christmas
mesh, with a Pingu-coloured texture.

## Why

The game froze with the fitted `[NOOT] Pingu Birkin` meshes, even after they were made to fit the
[mesh size budget](mesh-size-budget.md) (see [mesh size results](mesh-size-results.md)). The
Christmas Birkin worked in the same scene, so the fault was in the fitted meshes. The fitted
files are kept in [`tools/noot/archive`](../../tools/noot/archive/README.md), which is not shipped.

## What changed

| Form | Skin folder | EMD | Christmas reference |
|---|---|---|---|
| 0x30 | `[NOOT] Pingu Birkin 1` | `EM030.EMD` | `[XMAS] Mutant Santa 1/em030.EMD` |
| 0x31 | `[NOOT] Pingu Birkin 2` | `EM031.EMD` | `[XMAS] Mutant Santa 2/em031.EMD` |
| 0x33 | `[NOOT] Pingu Birkin 4` | `EM033.EMD` | `[XMAS] Mutant Santa 3/EM033.EMD` |
| 0x34 | `[NOOT] Pingu Birkin 5` | `EM034.EMD` | `[XMAS] Mutant Santa 4/em034.EMD` |

Each EMD is the Christmas one, byte for byte.

Each TIM is the Christmas TIM with only its palette colours changed:

- the black body and wings
- the white belly areas
- the orange feet and beak
- Pingu's eye colours

The colour mappings are in `tools/noot/birkin-palettes/`, in the format that
`tools/noot/tim_palette_remap.py` reads. The [repaint notes](../noot-birkin-repaint.md) describe
how the rules work.

## What stayed

- The folder names, so the skins are still `[NOOT] Pingu Birkin 1`, `2`, `4` and `5`.
- The sound files in each folder.
- The TIM file size and palette count, which match the Christmas TIMs.

So the skin count and the sounds are unchanged.

## Where things are

- `tools/noot/archive/`: the old fitted EMDs for forms 0x30, 0x31, 0x33 and 0x34.
- `tools/noot/birkin-palettes/`: the colour mappings, one JSON file for each form.
- `tools/noot/tim_palette_remap.py`: the remap tool. `--report` prints each palette entry before and after.
- `tools/noot/repaint_birkin.py`: the regenerate script. It rewrites the four TIMs from the
  Christmas TIMs and the mappings. Run it with `python tools/noot/repaint_birkin.py`.

The fitter no longer builds Birkin skins. `tools/noot/build-bosses.sh` and `build-bosses.ps1`
leave the Birkin forms out, and the render check in `NootBossSkinTests` no longer covers them.

## Tests

`NootBirkinSkinMatchTests` checks each Birkin skin against its Christmas reference:

- the EMD must be byte-identical to the Christmas EMD
- the TIM must have the same file size and palette count as the Christmas TIM

`tests/test_tim_palette_remap.py` and `tests/test_repaint_birkin.py` cover the remap tool and the
regenerate script.

## What to expect

The shape stays Santa-like, in Pingu's colours. It has not yet been confirmed in game.

For the rendered comparison, see [repainted Birkin renders](birkin-repaint-renders.md).
