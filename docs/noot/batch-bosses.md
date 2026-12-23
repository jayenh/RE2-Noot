# Noot boss skins

Pingu skins for the Tyrants, G and Birkin, with one folder per skeleton group under
`Noot Files/DATAPACKS/NootEdition/data/re2/emd`. The build bakes them into
`datapacks/NootEdition` (see `docs/datapacks.md`).

To regenerate them, run `tools/noot/build-bosses.sh` or `tools/noot/build-bosses.ps1`.
The fitting method is described in `fitter.md`. Sounds are covered in `sounds.md`.

## IDs covered

Each is fitted to the EMD shown (under the Christmas `emd` folder), and stretched to the size
the inventory gives for its ID.

| ID | Folder | Made from |
|---|---|---|
| 0x27 | `[NOOT] Pingu G Embryo` | `[XMAS] Presents/EM027.EMD` |
| 0x28 | `[NOOT] Pingu G Adult` | `[XMAS] G Santa/em028.EMD` |
| 0x2A | `[NOOT] Pingu Tyrant 1` | `[XMAS] Giga Santa/em02a.EMD` |
| 0x2B | `[NOOT] Pingu Tyrant 2` | `[XMAS] Super Santa/EM02B.EMD` |
| 0x2C | `[NOOT] Pingu Tyrant 3` | `[XMAS] Super Santa/em02c.EMD` |
| 0x30 | `[NOOT] Pingu Birkin 1` | `[XMAS] Mutant Santa 1/em030.EMD` |
| 0x31 | `[NOOT] Pingu Birkin 2` | `[XMAS] Mutant Santa 2/em031.EMD` |
| 0x33 | `[NOOT] Pingu Birkin 4` | `[XMAS] Mutant Santa 3/EM033.EMD` |
| 0x34 | `[NOOT] Pingu Birkin 5` | `[XMAS] Mutant Santa 4/em034.EMD` |
| 0x36 | `[NOOT] Pingu G5` | `[XMAS] Mutant Santa 5/em036.EMD` |
| 0x37 | `[NOOT] Pingu G5 Tentacle` | `[XMAS] Mutant Santa 5/em037.EMD` |

0x32 is missing, as it has no reference model; see `known-gaps.md`.

## 0x36

Its morph data needs 635 vertices kept free, which leaves too little room in a mesh part for
all of Pingu. `tools/NootBoss` runs the fitter and then merges Pingu's vertices until the two
large parts are within the limits in `fitter.md`, so this Pingu has less detail, especially
in the morphing part.

## Compromises

- **Looks and hit areas.** The overall size matches the inventory, but nothing has been tried
  in the game, so neither the looks nor the hit areas are confirmed.
- **Names.** 0x2C, 0x36 and 0x37 have no name in the inventory, so their folder names are
  descriptive guesses.

## Effect on skin settings

Skins are chosen by their position in an alphabetical list, so adding these folders moves the
ones after them. Settings or seeds saved earlier may select different skins, and should be
checked.
