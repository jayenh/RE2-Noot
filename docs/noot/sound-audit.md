# Zombie sound audit

`tools/NootSoundAudit` shows why a [NOOT] zombie can still make normal zombie noises. It
reports the sap file behind each zombie sound bank (1, 9, 45, 46 and 47), how many slots
each sap has, and which slots the [NOOT] zombie skin folders write. It changes nothing in
your game install.

## Running it on Windows

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and a clone of this
repository with its submodules (`git submodule update --init --recursive`). In PowerShell, from
the repository folder, give it the folder RE2 is installed in (the one you give BioRand):

```powershell
dotnet run --project tools/NootSoundAudit -- --game-dir "C:\path\to\Resident Evil 2" --out sound-audit.md
```

Without `--out` the report is printed instead. It looks for `common\sound\enemy` in the
`data` folder of the install, then in the install itself.

Without `--game-dir`, slot counts are the expected ones in `tools/noot/zombie-sap-slots.json`,
and missing slots are measured against them. That report, made from the
repository's data, is in [sound-audit-report.md](sound-audit-report.md):

```powershell
dotnet run --project tools/NootSoundAudit -- --out docs/noot/sound-audit-report.md
```

## Reading the report

- **Uncovered banks** keep the game's own sounds as far as the code shows. Bank 1 (Brad) uses
  the inferred Noot mode sap; see [brad-sounds.md](brad-sounds.md).
- **Slots missing** are slots in your sap that no file in the skin folder writes, so they keep
  their normal sound.
- A slot count of `unknown` with `--game-dir` means that sap file was not found.

## Creature output

The report ends with **Creature sound banks**: the non-boss creatures, one row per bank and sap.

- **Sap in code** is what `GetEnemySapNumber` returns. `MISSING` means it returns nothing.
- **Sap checked** is the code's sap, or else the one in `tools/noot/creature-sound-banks.json`.
  `unknown` means neither has one.
- **Slots written** come from the `enemyNN_i.wav` (or `.ogg`) files of the [NOOT] folders for
  any creature on that bank. It lists what the folders hold, not what a randomiser run copies.
- **Slots in sap** marked `(unconfirmed)` are the highest slot in any datapack plus 1, so the
  game's sap may hold more. Give `--game-dir` to measure them.
- A bank of `none` means `SetEnemy` sets no sound bank for that creature.

`creature-sound-banks.json` holds the expected bank, sap and slot counts. Its saps are inferred
from the files in the [NOOT] folders and have not been checked against the game.
