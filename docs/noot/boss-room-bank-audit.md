# Boss room sound bank audit

Original boss rooms keep the sound bank their script gives each boss. With `--game-dir`,
[NootSoundAudit](sound-audit.md) reads every room of your game install and ends its report with a
**Boss room banks** section. It changes nothing in the install.

```powershell
dotnet run --project tools/NootSoundAudit -- --game-dir "C:\path\to\Resident Evil 2" --out sound-audit.md
```

## Reading the section

- The first table has one row per boss type (the list in [boss-sounds.md](boss-sounds.md)) with
  the distinct banks found. `none` means no room uses that type.
- The second table lists each room, player and bank. Scenarios A and B share a room script, so
  they are not told apart.
- **NO SAP** marks a bank with no [NOOT] sap. Only the banks the code gives a boss with a sap
  (18, 20, 21 and 24) have one. Bank 0 is muted and never marked.
- Without `--game-dir`, or if the `Pl0\Rdt` and `Pl1\Rdt` folders are not found, the section says
  the scan was skipped.
- Rooms that could not be read are named below the tables.

`--room-banks` still prints only the [zombie table](zombie-room-bank-audit.md).
