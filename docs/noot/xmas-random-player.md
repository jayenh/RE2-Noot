# [XMAS] only when Random option

The **[XMAS] only when Random** checkbox sits under the **Change Player Character** dropdowns in the
options panel. It sets `RandoConfig.XmasOnlyRandomPlayer`, which is off by default. When it is on,
a player slot set to Random only picks from characters whose name starts with `[XMAS]`. A character
chosen by name is not changed. The checkbox is `chkXmasOnlyRandomPlayer` in `biorand/MainWindow.xaml`,
and its label is "[XMAS] only when Random".

## What it changes

Random player choice runs in `BaseRandomiser.PreGenerate` (`IntelOrca.Biohazard.BioRand/BaseRandomiser.cs`)
and only when **Change Player Character** is on. For each slot whose value is `0` (Random):

- Player0 (`pld0`, Leon in RE2) and Player1 (`pld1`, Claire in RE2) are both affected. The
  candidates come from `GetPlayerCharacters`, which lists the folders under `pld0` and `pld1`.
- With the flag on, `FilterPlayerCandidates` keeps only names that start with `[XMAS]`.
- The match is an ordinal, case-sensitive prefix test on the name. Nothing else is checked. A
  character from another pack is not included, even if it is themed for Christmas, unless its name
  starts with `[XMAS]`.
- A slot that was set to a specific character keeps it. The flag only applies to Random slots.
- With the flag off, the candidate list is the full list, as before.

With the flag on, the candidate list is shorter, so the seeded random choice can land on a different
character than the same seed gives with the flag off.

## Fallback

If no candidate starts with `[XMAS]`, the randomiser uses every character for that slot. It writes
this line to the generation log:

- `No [XMAS] characters for Player0, choosing from all characters`
- `No [XMAS] characters for Player1, choosing from all characters`

The line is written to `log_pl<player>.txt` in the mod folder, where `<player>` is the seed's player
number, not the slot number. The line is written only when the flag is on and the list has no
`[XMAS]` names. With the flag off, no line is written.

## Seed storage

`RandoConfig.ToString` and `FromString` (`IntelOrca.Biohazard.BioRand/RandoConfig.cs`) store the flag
as one more optional digit after the `NootNootBosses` digit:

| `NootNootBosses` | `XmasOnlyRandomPlayer` | End of the config string |
|---|---|---|
| off | off | nothing added |
| on | off | block, then `1` for bosses |
| off | on | block, then `0` for bosses, then `1` |
| on | on | block, then `1` for bosses, then `1` |

- When the flag is on, the extended skin block is always written, even if it is all zeros, and a
  bosses digit is written before the flag digit. The bosses digit is `0` when bosses are off.
- When the flag is off, nothing is added. A default config string is the same as before.
- When reading, only the digit `1` turns the flag on. A missing digit or any other value means off.
- Older strings, with or without the block, decode with the flag off and re-encode unchanged.
- Builds that predate the flag never read the extra digit, so they read the other settings as before.

`Clone`, `WithSeed` and `WithPlayerScenario` copy a config through its string, so they keep the flag.

## Tests

- `biorand-cli.Tests/XmasRandomPlayerTests.cs` checks that only `[XMAS]` names are picked, that the
  full list is used when the flag is off or no `[XMAS]` name exists, that chosen characters are left
  alone, and that the fallback line is written for both slots.
- `biorand-cli.Tests/RandoConfigXmasOnlyRandomPlayerTests.cs` checks the default, old-string decoding,
  round trips and the digit placement.

## Related

- [Options panel and CLI toggle](ui.md): the NPC **[XMAS] only** checkbox, which is a different option
- [Bosses setting](bosses-config.md): the digit that comes just before this one
