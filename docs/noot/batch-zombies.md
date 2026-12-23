# Noot zombie skins (0x10-0x1F)

Every zombie ID has a Pingu skin in one folder,
`Noot Files/DATAPACKS/NootEdition/data/re2/emd/[NOOT] Pingu Zombie`. All zombies share one
skeleton group (G01 in `enemy-inventory.md`). The build bakes it into
`datapacks/NootEdition` (see `docs/datapacks.md`).

To regenerate it, run `tools/noot/build-zombies.sh` or `tools/noot/build-zombies.ps1`. The
method is described in `fitter.md`. The models have no sounds, so zombies keep their own.

## IDs covered

| ID | Name | Fitted to (`[XMAS] Zombies.Jumpers`) |
|---|---|---|
| 0x10 | Zombie cop | `EM010.EMD` |
| 0x11 | Zombie Brad | `EM011.EMD` |
| 0x12 | Zombie guy 1 | `EM012.EMD` |
| 0x13 | Zombie girl | `EM013.EMD` |
| 0x14 | - | copy of 0x10 |
| 0x15 | Zombie test subject | `EM015.EMD` |
| 0x16 | Zombie scientist | `EM016.EMD` |
| 0x17 | Zombie naked | `EM017.EMD` |
| 0x18 | Zombie guy 2 | `EM018.EMD` |
| 0x19-0x1D | - | copy of 0x10 |
| 0x1E | Zombie guy 3 | `EM01E.EMD` |
| 0x1F | Zombie random | `EM01F.EMD` |

## Compromises

- **IDs without a model.** The repository has no model for 0x14 or 0x19-0x1D, so they are
  copies of 0x10, including its animations.
- **One fit per ID.** Although the skeletons match, each EMD holds its own animations and
  proportions, so each ID with a model is fitted to its own. Some results come out identical.
- **Reskins as targets.** Skeletons, animations and sizes come from the Christmas reskins,
  not the original game files.
- **Smaller textures.** 0x12, 0x1E and 0x1F allow a 512×256 texture. Pingu only needs
  256×256.
- **Looks.** All zombies look the same apart from their proportions: the girl, the naked
  zombie and the rest have no features of their own.
- **Not tried in the game.** The files have only been checked by reading them back.

## Effect on skin settings

Skins are chosen by their position in an alphabetical list, and `[NOOT]` sorts before
`[XMAS]`. Settings or seeds saved before this pack was added may therefore select different
skins, and should be checked.
