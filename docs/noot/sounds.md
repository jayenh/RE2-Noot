# Noot sounds

`[NOOT]` skin folders carry `enemyNN_i.wav` files, each a copy of one of the 12 Pingu clips
(`enemy06_0.wav` to `enemy06_11.wav` in `[XMAS] Pingu`). The randomiser writes each file into
slot `i` of `enemyNN.sap`.

`tools/noot/sound-map.json` holds the clip and role for each slot listed in the tables below, and
the saps for every folder. The build fills in the other slots of some saps, see below. To change
a clip, edit `sound-map.json` and run `tools/noot/build-sounds.sh` (needs Python) or
`tools/noot/build-sounds.ps1`, then commit the files.

## How saps and slots were chosen

- An ID's sap is the one from `GetEnemySapNumber`. Where that returns 0, it is every sap
  replaced by the Christmas skins of that ID.
- Every slot of each non-boss creature's sap is filled. `tools/noot/creature-sound-banks.json`
  gives each sap's slot count, and the build writes every slot the map leaves out. The
  bank-to-sap table is in [creature-saps.md](creature-saps.md), and the folders are in
  [creature-sound-coverage.md](creature-sound-coverage.md).
- A slot the game's sap does not have is skipped and logged, for example
  `Skipping sounds beyond the 6 slots of enemy06.sap`. So a slot count that is too high does no
  harm, and a count that is too low leaves the game's own noises in the higher slots.
- Nothing in the repository says what any slot is for, including the dog's: the groan, hurt and
  death roles are unknown. So every role is `unknown` and slot `i` uses clip `i` modulo 12. Clips
  may therefore play for the wrong action. Nobody has listened to the result in the game.

Zombie folders also get every slot of every sap in `tools/noot/zombie-sap-slots.json`, including
Brad's `enemy37`; see [zombie-sound-coverage.md](zombie-sound-coverage.md).

## Checking coverage

`biorand-cli.Tests/NootCreatureSapCoverageTests.cs` fails if a `[NOOT]` non-boss creature can
still make a normal noise, because one of its sap's slots is not replaced. Run it with:

```bash
dotnet test biorand-cli.Tests/biorand-cli.Tests.csproj -c Release --filter NootCreatureSapCoverageTests
```

To check the slot counts against your own game install, run `tools/NootSoundAudit` with
`--game-dir`. Its setup and the report format are in [sound-audit.md](sound-audit.md). Its
Creature sound banks table lists any slot that is missing.

## Arms and Alligator

`[NOOT] Pingu Arms` (sap `enemy15`) and `[NOOT] Pingu Alligator` (sap `enemy17`) get an
`enemyNN_i.wav` for every slot 0-27 of their sap, with the same Pingu clips as the zombies. Their
saps and slot count are unconfirmed; see [arms-alligator-sounds.md](arms-alligator-sounds.md).

Boss folders also get every slot of their saps in `tools/noot/boss-sap-slots.json`, beyond the
tables below; see [boss-sound-files.md](boss-sound-files.md).

## Shared saps

`enemy13` is in both `[NOOT] Pingu Ivy` and `[NOOT] Pingu Vines`. The map is per slot, not per
folder, so both get identical files and it does not matter which one is applied.

## Limit of the randomiser

For an ID whose sap number is 0, the randomiser writes only one of the folder's saps: the
first that has not been replaced yet. So `[NOOT] Pingu Birkin 1` changes `enemy19` or
`enemy20`, not both, unless another skin supplies the other.

## Saps

| Sap | Folders (`[NOOT] Pingu ...`) | Slots written | Indices |
|---|---|---|---|
| `enemy04` | `Zombie` | 14 | 0-13 |
| `enemy05` | `Zombie` | 14 | 0-13 |
| `enemy06` | `Quadruped` | 12 | 0-11 |
| `enemy07` | `Crow` | 7 | 0-6 |
| `enemy08` | `Licker` | 11 | 0-10 |
| `enemy09` | `Licker` | 11 | 0-10 |
| `enemy11` | `Spider` | 11 | 0-10 |
| `enemy13` | `Ivy`, `Vines` | 14 | 0-13 |
| `enemy14` | `Vines` | 14 | 0-13 |
| `enemy16` | `G Embryo` | 1 | 1 |
| `enemy18` | `Moth` | 8 | 0-7 |
| `enemy19` | `Birkin 1` | 2 | 0, 2 |
| `enemy20` | `Birkin 1` | 3 | 0, 2, 7 |
| `enemy23` | `Birkin 4` | 15 | 0-14 |
| `enemy50` | `Zombie` | 28 | 0-27 |
| `enemy52` | `Zombie` | 28 | 0-27 |
| `enemy59` | `G Adult` | 4 | 1, 10, 11, 19 |

## Slots

| Sap | Slot | Role | Pingu clip |
|---|---|---|---|
| `enemy04` | 0 | unknown | 0 |
| `enemy04` | 1 | unknown | 1 |
| `enemy04` | 2 | unknown | 2 |
| `enemy04` | 3 | unknown | 3 |
| `enemy04` | 4 | unknown | 4 |
| `enemy04` | 5 | unknown | 5 |
| `enemy04` | 6 | unknown | 6 |
| `enemy04` | 7 | unknown | 7 |
| `enemy04` | 8 | unknown | 8 |
| `enemy04` | 9 | unknown | 9 |
| `enemy04` | 10 | unknown | 10 |
| `enemy04` | 11 | unknown | 11 |
| `enemy04` | 12 | unknown | 0 |
| `enemy04` | 13 | unknown | 1 |
| `enemy05` | 0 | unknown | 0 |
| `enemy05` | 1 | unknown | 1 |
| `enemy05` | 2 | unknown | 2 |
| `enemy05` | 3 | unknown | 3 |
| `enemy05` | 4 | unknown | 4 |
| `enemy05` | 5 | unknown | 5 |
| `enemy05` | 6 | unknown | 6 |
| `enemy05` | 7 | unknown | 7 |
| `enemy05` | 8 | unknown | 8 |
| `enemy05` | 9 | unknown | 9 |
| `enemy05` | 10 | unknown | 10 |
| `enemy05` | 11 | unknown | 11 |
| `enemy05` | 12 | unknown | 0 |
| `enemy05` | 13 | unknown | 1 |
| `enemy06` | 0 | unknown | 0 |
| `enemy06` | 1 | unknown | 1 |
| `enemy06` | 2 | unknown | 2 |
| `enemy06` | 3 | unknown | 3 |
| `enemy06` | 4 | unknown | 4 |
| `enemy06` | 5 | unknown | 5 |
| `enemy06` | 6 | unknown | 6 |
| `enemy06` | 7 | unknown | 7 |
| `enemy06` | 8 | unknown | 8 |
| `enemy06` | 9 | unknown | 9 |
| `enemy06` | 10 | unknown | 10 |
| `enemy06` | 11 | unknown | 11 |
| `enemy07` | 0 | unknown | 0 |
| `enemy07` | 1 | unknown | 1 |
| `enemy07` | 2 | unknown | 2 |
| `enemy07` | 3 | unknown | 3 |
| `enemy07` | 4 | unknown | 4 |
| `enemy07` | 5 | unknown | 5 |
| `enemy07` | 6 | unknown | 6 |
| `enemy08` | 0 | unknown | 0 |
| `enemy08` | 1 | unknown | 1 |
| `enemy08` | 2 | unknown | 2 |
| `enemy08` | 3 | unknown | 3 |
| `enemy08` | 4 | unknown | 4 |
| `enemy08` | 5 | unknown | 5 |
| `enemy08` | 6 | unknown | 6 |
| `enemy08` | 7 | unknown | 7 |
| `enemy08` | 8 | unknown | 8 |
| `enemy08` | 9 | unknown | 9 |
| `enemy08` | 10 | unknown | 10 |
| `enemy09` | 0 | unknown | 0 |
| `enemy09` | 1 | unknown | 1 |
| `enemy09` | 2 | unknown | 2 |
| `enemy09` | 3 | unknown | 3 |
| `enemy09` | 4 | unknown | 4 |
| `enemy09` | 5 | unknown | 5 |
| `enemy09` | 6 | unknown | 6 |
| `enemy09` | 7 | unknown | 7 |
| `enemy09` | 8 | unknown | 8 |
| `enemy09` | 9 | unknown | 9 |
| `enemy09` | 10 | unknown | 10 |
| `enemy11` | 0 | unknown | 0 |
| `enemy11` | 1 | unknown | 1 |
| `enemy11` | 2 | unknown | 2 |
| `enemy11` | 3 | unknown | 3 |
| `enemy11` | 4 | unknown | 4 |
| `enemy11` | 5 | unknown | 5 |
| `enemy11` | 6 | unknown | 6 |
| `enemy11` | 7 | unknown | 7 |
| `enemy11` | 8 | unknown | 8 |
| `enemy11` | 9 | unknown | 9 |
| `enemy11` | 10 | unknown | 10 |
| `enemy13` | 0 | unknown | 0 |
| `enemy13` | 1 | unknown | 1 |
| `enemy13` | 2 | unknown | 2 |
| `enemy13` | 3 | unknown | 3 |
| `enemy13` | 4 | unknown | 4 |
| `enemy13` | 5 | unknown | 5 |
| `enemy13` | 6 | unknown | 6 |
| `enemy13` | 7 | unknown | 7 |
| `enemy13` | 8 | unknown | 8 |
| `enemy13` | 9 | unknown | 9 |
| `enemy13` | 10 | unknown | 10 |
| `enemy13` | 11 | unknown | 11 |
| `enemy13` | 12 | unknown | 0 |
| `enemy13` | 13 | unknown | 1 |
| `enemy14` | 0 | unknown | 0 |
| `enemy14` | 1 | unknown | 1 |
| `enemy14` | 2 | unknown | 2 |
| `enemy14` | 3 | unknown | 3 |
| `enemy14` | 4 | unknown | 4 |
| `enemy14` | 5 | unknown | 5 |
| `enemy14` | 6 | unknown | 6 |
| `enemy14` | 7 | unknown | 7 |
| `enemy14` | 8 | unknown | 8 |
| `enemy14` | 9 | unknown | 9 |
| `enemy14` | 10 | unknown | 10 |
| `enemy14` | 11 | unknown | 11 |
| `enemy14` | 12 | unknown | 0 |
| `enemy14` | 13 | unknown | 1 |
| `enemy16` | 1 | unknown | 1 |
| `enemy18` | 0 | unknown | 0 |
| `enemy18` | 1 | unknown | 1 |
| `enemy18` | 2 | unknown | 2 |
| `enemy18` | 3 | unknown | 3 |
| `enemy18` | 4 | unknown | 4 |
| `enemy18` | 5 | unknown | 5 |
| `enemy18` | 6 | unknown | 6 |
| `enemy18` | 7 | unknown | 7 |
| `enemy19` | 0 | unknown | 0 |
| `enemy19` | 2 | unknown | 2 |
| `enemy20` | 0 | unknown | 0 |
| `enemy20` | 2 | unknown | 2 |
| `enemy20` | 7 | unknown | 7 |
| `enemy23` | 0 | unknown | 0 |
| `enemy23` | 1 | unknown | 1 |
| `enemy23` | 2 | unknown | 2 |
| `enemy23` | 3 | unknown | 3 |
| `enemy23` | 4 | unknown | 4 |
| `enemy23` | 5 | unknown | 5 |
| `enemy23` | 6 | unknown | 6 |
| `enemy23` | 7 | unknown | 7 |
| `enemy23` | 8 | unknown | 8 |
| `enemy23` | 9 | unknown | 9 |
| `enemy23` | 10 | unknown | 10 |
| `enemy23` | 11 | unknown | 11 |
| `enemy23` | 12 | unknown | 0 |
| `enemy23` | 13 | unknown | 1 |
| `enemy23` | 14 | unknown | 2 |
| `enemy50` | 0 | unknown | 0 |
| `enemy50` | 1 | unknown | 1 |
| `enemy50` | 2 | unknown | 2 |
| `enemy50` | 3 | unknown | 3 |
| `enemy50` | 4 | unknown | 4 |
| `enemy50` | 5 | unknown | 5 |
| `enemy50` | 6 | unknown | 6 |
| `enemy50` | 7 | unknown | 7 |
| `enemy50` | 8 | unknown | 8 |
| `enemy50` | 9 | unknown | 9 |
| `enemy50` | 10 | unknown | 10 |
| `enemy50` | 11 | unknown | 11 |
| `enemy50` | 12 | unknown | 0 |
| `enemy50` | 13 | unknown | 1 |
| `enemy50` | 14 | unknown | 2 |
| `enemy50` | 15 | unknown | 3 |
| `enemy50` | 16 | unknown | 4 |
| `enemy50` | 17 | unknown | 5 |
| `enemy50` | 18 | unknown | 6 |
| `enemy50` | 19 | unknown | 7 |
| `enemy50` | 20 | unknown | 8 |
| `enemy50` | 21 | unknown | 9 |
| `enemy50` | 22 | unknown | 10 |
| `enemy50` | 23 | unknown | 11 |
| `enemy50` | 24 | unknown | 0 |
| `enemy50` | 25 | unknown | 1 |
| `enemy50` | 26 | unknown | 2 |
| `enemy50` | 27 | unknown | 3 |
| `enemy52` | 0 | unknown | 0 |
| `enemy52` | 1 | unknown | 1 |
| `enemy52` | 2 | unknown | 2 |
| `enemy52` | 3 | unknown | 3 |
| `enemy52` | 4 | unknown | 4 |
| `enemy52` | 5 | unknown | 5 |
| `enemy52` | 6 | unknown | 6 |
| `enemy52` | 7 | unknown | 7 |
| `enemy52` | 8 | unknown | 8 |
| `enemy52` | 9 | unknown | 9 |
| `enemy52` | 10 | unknown | 10 |
| `enemy52` | 11 | unknown | 11 |
| `enemy52` | 12 | unknown | 0 |
| `enemy52` | 13 | unknown | 1 |
| `enemy52` | 14 | unknown | 2 |
| `enemy52` | 15 | unknown | 3 |
| `enemy52` | 16 | unknown | 4 |
| `enemy52` | 17 | unknown | 5 |
| `enemy52` | 18 | unknown | 6 |
| `enemy52` | 19 | unknown | 7 |
| `enemy52` | 20 | unknown | 8 |
| `enemy52` | 21 | unknown | 9 |
| `enemy52` | 22 | unknown | 10 |
| `enemy52` | 23 | unknown | 11 |
| `enemy52` | 24 | unknown | 0 |
| `enemy52` | 25 | unknown | 1 |
| `enemy52` | 26 | unknown | 2 |
| `enemy52` | 27 | unknown | 3 |
| `enemy59` | 1 | unknown | 1 |
| `enemy59` | 10 | unknown | 10 |
| `enemy59` | 11 | unknown | 11 |
| `enemy59` | 19 | unknown | 7 |
