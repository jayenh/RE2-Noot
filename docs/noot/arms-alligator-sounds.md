# [NOOT] Arms and Alligator sound files

`[NOOT] Pingu Arms` and `[NOOT] Pingu Alligator` have an `enemyNN_i.wav` for every slot 0-27 of
their sap, so Arms and Alligator no longer play the game's zombie noises in Noot mode.

| Folder | Creature | Sap | Slot count | Slots written |
|---|---|---|---|---|
| `[NOOT] Pingu Arms` | Arms (0x2D, bank 17) | `enemy15` | 28 | 0-27 |
| `[NOOT] Pingu Alligator` | Alligator (0x23, no bank) | `enemy17` | 28 | 0-27 |

## Slot count

Neither the game's sap files nor a Christmas skin shows how many slots these saps have, so the
count is 28, the largest count known for any enemy sap (the zombie and Tyrant saps). The
randomiser skips and logs a slot the game's sap does not have, so a count that is too high does
no harm; one that is too low leaves the game's own noises in the higher slots.

The count is set in `tools/noot/creature-sound-banks.json`. `tools/noot/build-sounds.sh` (or
`.ps1`) reads it and writes the files, with slot `i` a copy of `enemy06_<i modulo 12>.wav` from
`[XMAS] Pingu`.

**Nothing here has been checked in the game.** The saps are unconfirmed too; see
[creature-saps.md](creature-saps.md).

To check, run the [sound audit](sound-audit.md) with `--game-dir`. If its Creature sound banks
table lists missing slots for `enemy15` or `enemy17`, raise the count in
`creature-sound-banks.json`, run the build script again and commit the files.
