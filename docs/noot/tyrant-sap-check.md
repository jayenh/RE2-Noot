# Tyrant sap check

[boss-sounds.md](boss-sounds.md) only guesses that Tyrant 2 (0x2B) and Tyrant 3 (0x2C) use
Tyrant 1's sap, `enemy12`. [NootSoundAudit](sound-audit.md) checks this against your game
install. It only reports and changes nothing.

**The guess stays in place until James sends measured output.**

## Running the check

```powershell
dotnet run --project tools/NootSoundAudit -- --game-dir "C:\path\to\Resident Evil 2" --out sound-audit.md
```

The report ends with **Tyrant sap check**, one row for each of 0x2A, 0x2B and 0x2C. Send that
file back.

## Columns

- **Banks in rooms**: the sound banks the room scripts give that Tyrant, as in
  [Boss room banks](boss-room-bank-audit.md).
- **Sap each bank loads**: known only for the banks the code gives a boss: 18 (`enemy12`),
  20 (`enemy16`), 21 (`enemy59`) and 24 (`enemy19`). Any other bank is `unknown`. These pairs
  come from the code; the audit cannot read them from the game.
- **Measured slots against [NOOT] skin**: the slot count of the sap file, the slots the skin
  writes, those it leaves unwritten, and those it writes that the sap does not have.

## Verdicts

Bank 0 is muted and is ignored.

| Verdict | Meaning | What to do |
|---|---|---|
| `confirmed` | Every bank found loads `enemy12` and the file was measured. | Listen in game, then boss-sounds.md can be updated. |
| `contradicted` | A bank found loads another sap whose file was measured. The verdict names it. Other banks may still load `enemy12`. | Change the mapping in a separate task. |
| `not measured` | No `--game-dir`, no room uses the Tyrant, a bank's sap is `unknown`, or a sap file is missing. | The guess stays. |

A difference in slot counts alone does not change the verdict. Slots the sap does not have are
skipped by the randomiser.
