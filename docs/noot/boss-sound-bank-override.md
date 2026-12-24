# Boss sound bank override

With **NootNootBosses** on, the randomiser sets the sound bank of the Tyrant, G and Birkin
opcodes in every room. It does this in `OverrideBossSoundBanks` in
`IntelOrca.Biohazard.BioRand/RE2/Re2Randomiser.cs`. Tests are in
`biorand-cli.Tests/NootBossSoundBankTests.cs`.

## What the override does

It runs over every room, for both players, on each `SceEmSet` opcode whose enemy type is a boss.
The boss types are Tyrant 1 to 3, G embryo, G adult, G5, G5 tentacle and Birkin 1 to 5.

- **Known boss:** the opcode gets the boss's known bank. The known banks are G embryo 20,
  G adult 21, Tyrant 1 18 and Birkin 1 24. Both the room's own opcodes and any added opcodes
  are changed.
- **Unknown boss:** Tyrant 2, Tyrant 3, Birkin 2 to 5, G5 and G5 tentacle have no known bank.
  The opcode keeps its bank from the room and the randomiser logs a line such as
  `<room>: no known sound bank for Tyrant 2, keeping bank 33`.
- **Bank 0:** muted bosses stay at bank 0 and are not logged.
- **Other enemies:** zombies, lickers and every other enemy are not touched.
- **Mode off:** with NootNootBosses off, nothing changes and no line is logged.

The override does not need NootNootMode. It only checks NootNootBosses.

## NootSoundAudit sections

Run this from the repository, with your own game path:

```powershell
dotnet run --project tools/NootSoundAudit -- --game-dir "C:\path\to\Resident Evil 2" --out sound-audit.md
```

The report is written to `sound-audit.md`. It ends with two sections.

- **Boss room banks** lists the banks each boss type uses in every room of your install. A
  bank with **NO SAP** has no [NOOT] sap. Only banks 18, 20, 21 and 24 have one. Bank 0 is muted.
  Without `--game-dir` the section says the scan was skipped. See
  [boss-room-bank-audit.md](boss-room-bank-audit.md) for how to read it.
- **Tyrant sap check** has one row each for Tyrant 1 (0x2A), Tyrant 2 (0x2B) and Tyrant 3
  (0x2C). It compares the sap the code gives each Tyrant with the sap each room bank loads and
  the measured slots. The verdict is `confirmed`, `contradicted` or `not measured`. The audit
  only reports. The Tyrant 2 and 3 sap is still a guess until measured output is checked. See
  [tyrant-sap-check.md](tyrant-sap-check.md) for the verdicts.

## Check in game

- [ ] Tyrant 1 in the police station plays Pingu sounds.
- [ ] The randomiser log shows `no known sound bank` lines for Tyrant 2 and Tyrant 3. A line
  appears only where the room gives that Tyrant a bank other than 0.
- [ ] Send the **Tyrant sap check** section (or the whole `sound-audit.md`) so the Tyrant 2 and
  3 guess can be fixed.
