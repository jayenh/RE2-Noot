# [NOOT] creature sound coverage

The [NOOT] folders for the non-boss creatures below have an `enemyNN_i.wav` for every slot of
their sap in `tools/noot/creature-sound-banks.json`. Arms and Alligator are in
[arms-alligator-sounds.md](arms-alligator-sounds.md).

| Creature | Bank | Folder | Sap | Slots |
|---|---|---|---|---|
| Dog | 12 | `[NOOT] Pingu Quadruped` | `enemy06` | 0-11 |
| Crow | 13 | `[NOOT] Pingu Crow` | `enemy07` | 0-6 |
| Licker (grey) | 14 | `[NOOT] Pingu Licker` | `enemy08` | 0-10 |
| Licker (red) | 51 | `[NOOT] Pingu Licker` | `enemy09` | 0-10 |
| Spider, Baby Spider | 16 | `[NOOT] Pingu Spider` | `enemy11` | 0-10 |
| Ivy, Purple Ivy | 19, 48 | `[NOOT] Pingu Ivy` | `enemy13` | 0-13 |
| Vines | none | `[NOOT] Pingu Vines` | `enemy13`, `enemy14` | 0-13 |
| Moth | 23 | `[NOOT] Pingu Moth` | `enemy18` | 0-7 |

Baby Spider has no skin of its own (see [known-gaps.md](known-gaps.md)), but the code gives it
the Spider's sap, so the Spider files cover its sounds. That sap is unconfirmed for Baby Spider.

**The counts have not been measured in the game.** Each is the highest slot in any datapack
plus 1. If a creature still makes its normal noises, run the [sound audit](sound-audit.md) with
`--game-dir`, raise the count in the table and run `tools/noot/build-sounds.sh` (or `.ps1`).
