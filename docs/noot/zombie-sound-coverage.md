# [NOOT] zombie sound coverage

Every [NOOT] zombie folder (IDs 0x10-0x1F; currently only `[NOOT] Pingu Zombie`) has a clip for
every slot in `tools/noot/zombie-sap-slots.json`. `tools/noot/build-sounds.sh` (or `.ps1`)
writes the files.

**The counts have not been measured.** Check them by running the
[audit tool](sound-audit.md) with `--game-dir` against your game install. If it lists missing
slots, raise the count in the table and run the build script again.

| Sap | Bank | Slots | New slots | Source of the count |
|---|---|---|---|---|
| `enemy04` | 47 | 14 | none | [sounds.md](sounds.md): slots 0-13 |
| `enemy05` | 46 | 14 | none | [sounds.md](sounds.md): slots 0-13 |
| `enemy37` | 1 (Brad) | 28 | 0-27 | No measured count. The randomiser writes the `enemy50` slots into it, so it takes 28 |
| `enemy50` | 9 | 28 | none | [sounds.md](sounds.md): slots 0-27 |
| `enemy52` | 45 | 28 | none | [sounds.md](sounds.md): slots 0-27 |

The code holds no slot count of its own for any of these saps; it reads each count from the
game's file and skips slots beyond it. `enemy37` is itself an inferred sap number; see
[brad-sounds.md](brad-sounds.md).

So if a zombie on bank 9, 45, 46 or 47 still makes its normal noises, this change does not fix
it: those saps already had every slot above.

## New slots

Only `enemy37` gained files. Slot `i` uses Pingu clip `i` modulo 12, that is
`enemy06_<clip>.wav` from `[XMAS] Pingu`.

| `enemy37` slot | Pingu clip |
|---|---|
| 0 | 0 |
| 1 | 1 |
| 2 | 2 |
| 3 | 3 |
| 4 | 4 |
| 5 | 5 |
| 6 | 6 |
| 7 | 7 |
| 8 | 8 |
| 9 | 9 |
| 10 | 10 |
| 11 | 11 |
| 12 | 0 |
| 13 | 1 |
| 14 | 2 |
| 15 | 3 |
| 16 | 4 |
| 17 | 5 |
| 18 | 6 |
| 19 | 7 |
| 20 | 8 |
| 21 | 9 |
| 22 | 10 |
| 23 | 11 |
| 24 | 0 |
| 25 | 1 |
| 26 | 2 |
| 27 | 3 |
