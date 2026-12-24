# UV coverage check

The [render check](render-check.md) counts colours in one pose, so it can pass a skin that
still shows some of the enemy's own texture. This check reads every polygon and every pixel
instead. From the repository root:

```
dotnet run --project tools/NootRender -- --coverage "<skin folder>"
dotnet run --project tools/NootRender -- --coverage-bosses "Noot Files/DATAPACKS/NootEdition/data/re2/emd"
```

`--coverage-bosses` checks the Tyrant, G and Birkin folders and ends with a summary table.
The command exits with 1 if anything is found, or a model cannot be checked.

## What it reports

- **Polygons outside the Pingu region.** The region is the left half of
  [Pingu's TIM](tim-uv.md): page 0, U 0 to 127, drawn with palette 0. A polygon is outside if
  it names another page or palette, or has a corner past U 127 or below the TIM. Every mesh
  part is checked. Parts beyond the last bone are marked `(swap-in)`. Triangles and quads are
  numbered separately in each part, from 0.
- **Other pixels.** Every page of the skin's TIM is compared, with every palette, to page 0
  and palette 0 of `[XMAS] Pingu/EM020.TIM`. All of them are checked, whether or not the mesh
  names them, as the game may pick its own. `--pingu-tim <TIM>` compares to another file.

## Boss summary

| Skin | Models | Polygons | Outside | Other pixel areas | Errors | Result |
|---|---|---|---|---|---|---|
| [NOOT] Pingu Birkin 1 | 1 | 1594 | 0 | 0 | 0 | pass |
| [NOOT] Pingu Birkin 2 | 1 | 1452 | 0 | 0 | 0 | pass |
| [NOOT] Pingu Birkin 4 | 1 | 2114 | 0 | 0 | 0 | pass |
| [NOOT] Pingu Birkin 5 | 1 | 3112 | 0 | 0 | 0 | pass |
| [NOOT] Pingu G Adult | 1 | 1640 | 0 | 0 | 0 | pass |
| [NOOT] Pingu G Embryo | 1 | 1430 | 0 | 0 | 0 | pass |
| [NOOT] Pingu G5 | 1 | 1772 | 0 | 0 | 0 | pass |
| [NOOT] Pingu G5 Tentacle | 1 | 1298 | 0 | 0 | 0 | pass |
| [NOOT] Pingu Tyrant 1 | 1 | 1684 | 0 | 0 | 0 | pass |
| [NOOT] Pingu Tyrant 2 | 1 | 2748 | 0 | 0 | 0 | pass |
| [NOOT] Pingu Tyrant 3 | 1 | 1044 | 0 | 0 | 0 | pass |

## What this does not explain

Players reported original texture (zombie faces, a yellow and blue belly) showing through
[NOOT] skins. The boss skin files in the repository hold nothing but Pingu, so this check does
not find the cause. The zombie skins pass too. The only skin that fails is the dog
(`[NOOT] Pingu Quadruped`), whose second page and palette are blank rather than Pingu.

Still to be ruled out: an older build or older generated skins on the player's machine, and
the game taking texture from somewhere other than the skin's own EMD and TIM. Neither can be
tested without the game.
