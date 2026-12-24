# [NOOT] boss sound files

Every Tyrant, G and Birkin `[NOOT]` folder has an `enemyNN_i.wav` for every expected slot of its
sap. The saps come from [boss-sounds.md](boss-sounds.md), the slot counts from
`tools/noot/boss-sap-slots.json`. There is no `[NOOT]` Birkin 3 folder.

`tools/noot/build-sounds.sh` (or `.ps1`) writes the files. One rule assigns the clips: slot `i`
is a copy of `enemy06_<i modulo 12>.wav` from `[XMAS] Pingu`, so the 12 clips cycle in order.

**Nothing here has been checked in the game.**

## Files

Each file is named `<sap>_<slot>.wav`.

| Folder | Sap | Slots in folder | Slots added |
|---|---|---|---|
| `[NOOT] Pingu Birkin 1` | `enemy19` | 0-2 | 1 |
| `[NOOT] Pingu Birkin 1` | `enemy20` | 0-7 | 1, 3-6 |
| `[NOOT] Pingu Birkin 2` | `enemy20` | 0-7 | 0-7 |
| `[NOOT] Pingu Birkin 4` | `enemy23` | 0-14 | none |
| `[NOOT] Pingu Birkin 5` | `enemy23` | 0-14 | 0-14 |
| `[NOOT] Pingu G Adult` | `enemy59` | 0-19 | 0, 2-9, 12-18 |
| `[NOOT] Pingu G Embryo` | `enemy16` | 0-1 | 0 |
| `[NOOT] Pingu G5` | `enemy59` | 0-19 | 0-19 |
| `[NOOT] Pingu G5 Tentacle` | `enemy59` | 0-19 | 0-19 |
| `[NOOT] Pingu Tyrant 1` | `enemy12` | 0-27 | 0-27 |
| `[NOOT] Pingu Tyrant 2` | `enemy12` | 0-27 | 0-27 |
| `[NOOT] Pingu Tyrant 3` | `enemy12` | 0-27 | 0-27 |

## Slot counts

The counts are not measured. All but `enemy12` are minimums: one more than the highest slot a
Christmas skin replaces. Nothing shows the size of the Tyrants' `enemy12`, so it takes 28, the
largest count known for any enemy sap. The randomiser skips and logs a slot the game's sap does
not have, so a count that is too high does no harm, and one that is too low leaves the game's
own noises in the higher slots.

To check, run the [sound audit](sound-audit.md) with `--game-dir`. If its Bosses table lists
missing slots, raise the count and run the build script again.
