# Boss sound banks and saps

Which `enemyNN.sap` each boss is taken to use, so `[NOOT]` skins can replace its noises. The
numbers come from `GetEnemySapNumber`. No `.wav` files have been added for this.

**Nothing here has been checked in the game.** Confidence means:

- **confirmed**: the code already had the number, or the Christmas skin of this boss replaces
  that sap.
- **guessed**: unconfirmed. No code or file says which sap this boss uses, so it borrows a
  related boss's. It is probably wrong, but the only sounds it can change are another boss's.

Bank is the sound bank the code gives the boss; `room` means it keeps the room's own, which the
repository does not record.

| ID | Boss | Bank | Sap | Slot count | Confidence | Basis |
|---|---|---|---|---|---|---|
| 0x27 | G Embryo | 20 | `enemy16` | at least 2 | confirmed | `[XMAS] Presents` |
| 0x28 | G Adult | 21 | `enemy59` | at least 20 | confirmed | `[XMAS] G Santa` |
| 0x2A | Tyrant 1 | 18 | `enemy12` | unknown | confirmed | Already in the code |
| 0x2B | Tyrant 2 | room | `enemy12` | unknown | guessed | Tyrant 1 |
| 0x2C | Tyrant 3 | room | `enemy12` | unknown | guessed | Tyrant 1 |
| 0x30 | Birkin 1 | 24 | `enemy19` (also `enemy20`) | at least 3 (8) | confirmed | `[XMAS] Mutant Santa 1` |
| 0x31 | Birkin 2 | room | `enemy20` | at least 8 | guessed | Birkin 1's other sap |
| 0x32 | Birkin 3 | room | `enemy23` | at least 15 | guessed | Birkin 4 (there is no `[NOOT]` skin) |
| 0x33 | Birkin 4 | room | `enemy23` | at least 15 | confirmed | `[XMAS] Mutant Santa 3` |
| 0x34 | Birkin 5 | room | `enemy23` | at least 15 | guessed | Birkin 4 |
| 0x36 | G5 | room | `enemy59` | at least 20 | guessed | G Adult |
| 0x37 | G5 Tentacle | room | `enemy59` | at least 20 | guessed | G Adult |

"At least" is one more than the highest slot the Christmas skin replaces
(`tools/noot/boss-sap-slots.json`).

## When the numbers are used

Apart from Tyrant 1's, which is unchanged, they apply only to `[NOOT]` skins: such a skin
writes its `enemyNN_i.wav` files for the boss's number and ignores other saps. Other skins and
runs without a `[NOOT]` skin behave as before. As for every skin, a slot the game's sap does
not have is skipped and logged.

## For the next task

- Name a boss skin's files after the sap in the table. `[NOOT] Pingu Birkin 1` can fill only
  `enemy19` this way; `enemy20` is left to the guess for Birkin 2.
- A shared sap is written once: the first boss processed claims it, even if its skin has no
  files for it. So while the guesses stand, Tyrant 2 and 3 add nothing when Tyrant 1 is also
  skinned.

## Checking a guess

Run the [sound audit](sound-audit.md) with `--game-dir`. Its Bosses table shows how many slots
each sap has in your install. To test a number, listen to that boss in a `[NOOT]` seed once its
sounds are added.
