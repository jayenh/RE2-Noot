# Noot creature skins

Pingu skins for the creatures that are neither zombies nor bosses, with one folder per
skeleton group under `Noot Files/DATAPACKS/NootEdition/data/re2/emd`. The build bakes them
into `datapacks/NootEdition` (see `docs/datapacks.md`).

To regenerate them, run `tools/noot/build-creatures.sh` or `tools/noot/build-creatures.ps1`.
The crow is made from a copy of Pingu with a larger beak, so the scripts need Python too.
Scores and renders are in `likeness-creatures.md`.
The fitting method is described in `fitter.md`. Sounds are covered in `sounds.md`.

## IDs covered

| ID | Name | Folder | Made from (under the Christmas `emd` folder) |
|---|---|---|---|
| 0x20 | Dog | `[NOOT] Pingu Quadruped` | copy of `[XMAS] Pingu/EM020.EMD` and `.TIM` |
| 0x21 | Crow | `[NOOT] Pingu Crow` | fitted to `[XMAS] Robin/em021.EMD` |
| 0x22 | Licker red | `[NOOT] Pingu Licker` | fitted to `[XMAS] Yeti/EM022.EMD` |
| 0x23 | Alligator | `[NOOT] Pingu Alligator` | fitted to `[XMAS] Pigs In Blankets/EM023.EMD` |
| 0x24 | Licker grey | `[NOOT] Pingu Licker` | fitted to `[XMAS] Elf 2/em024.emd` |
| 0x25 | Spider | `[NOOT] Pingu Spider` | fitted to `[XMAS] Turkey/EM025.EMD` |
| 0x2D | Zombie arms | `[NOOT] Pingu Arms` | fitted to `[XMAS] Arms/EM02D.EMD` |
| 0x2E | Ivy | `[NOOT] Pingu Ivy` | fitted to `[XMAS] Christmas Tree/EM02E.EMD` |
| 0x2F | Vines | `[NOOT] Pingu Vines` | fitted to `[XMAS] Elf 1/EM02F.EMD` |
| 0x39 | Ivy purple | `[NOOT] Pingu Ivy` | fitted to `[XMAS] Christmas Tree/EM039.EMD` |
| 0x3A | Giant moth | `[NOOT] Pingu Moth` | fitted to `[XMAS] Fairy/EM03A.EMD` |

0x26, 0x29 and 0x3B are missing; see `known-gaps.md`.

## Compromises

- **IDs sharing a skeleton.** The two lickers, and the two ivies, each share a folder. Each ID
  is still fitted to its own EMD, because that holds its own animations and proportions. The
  two ivy results are identical; the lickers differ.
- **G embryo and G adult.** 0x27 and 0x28 are left out, as part of the G bosses.
- **Looks.** See `likeness-creatures.md`.
- **Not tried in the game.** The files have only been checked by reading them back.

## Effect on skin settings

Skins are chosen by their position in an alphabetical list, so adding these folders moves the
ones after them. Settings or seeds saved earlier may select different skins, and should be
checked.
