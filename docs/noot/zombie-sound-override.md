# Zombie sound bank override

With Noot Noot mode on, every zombie in every room is set to the sound bank for its type. This
covers rooms the enemy randomiser leaves alone, so Pingu-skinned zombies make Pingu sounds there
too.

## The cause

Each room's script has a `SceEmSet` opcode for every enemy in it. That opcode names a sound bank,
and the bank decides which `enemy*.sap` file the zombie uses for its sounds.

The enemy randomiser only rewrites the rooms it changes. In a room it leaves alone, the zombie
keeps the bank from the original script. A Pingu-skinned zombie in such a room therefore played
normal zombie sounds.

## What the override does

The override is `OverrideZombieSoundBanks` in
[`Re2Randomiser.cs`](../../IntelOrca.Biohazard.BioRand/RE2/Re2Randomiser.cs). It is called from
`RandomizeEnemySkins`, the enemy skin step of generation, which for RE2 runs when
`RandomEnemySkins`, `NootNootMode` or `NootNootBosses` is on. The override itself runs only with
`NootNootMode` on. The step comes after the enemy randomiser has changed its rooms (when Random
Enemies is on), so the override covers both changed and unchanged rooms.

For each `SceEmSet` opcode in every room (`gameData.Rdts`):

- If the opcode's type is a zombie, its bank is set to `Re2EnemyHelper.GetZombieSoundBank(type)`.
- Bank 0 is skipped. It is a muted dead zombie and must stay silent.
- Non-zombie opcodes are not touched.

The bank for each zombie type:

| Zombie | Bank |
| --- | --- |
| Cop, Guy 1, Guy 2, Guy 3, Random | 9 |
| Girl | 45 |
| Naked | 46 |
| Scientist, Test subject | 47 |
| Brad | 1 |

Nothing changes with Noot Noot mode off.

The override runs after the existing swap of bank 5 to bank 9. A zombie that was in bank 5 is
therefore also set to the bank for its type, which is not always 9.

## Checking the bank in a room

Run the room bank audit against your game install to list the banks each zombie type uses in every
room. See [zombie-room-bank-audit.md](zombie-room-bank-audit.md) for the full table. The command
from the repository folder is:

```powershell
dotnet run --project tools/NootSoundAudit -- --game-dir "C:\path\to\Resident Evil 2" --room-banks --out room-banks.md
```

The audit changes nothing in the install.

## In-game check

1. Rebuild biorand from this branch.
2. Generate a seed with Noot Noot mode on.
3. Open `log_pl0.txt` (Leon) or `log_pl1.txt` (Claire) in the mod output folder and find a room
   with no `Randomizing room ... with enemy` line. The randomiser left that room alone.
4. Install the generated mod, start the game, and visit that room.
5. The zombies there should make Pingu sounds.

## Risk

This has not been tested in game. The game loads a room's sound memory per bank, so the sounds a
zombie plays depend on which bank is loaded for its room. The override only changes the bank number
in the script; whether the game plays the Pingu sounds from that bank has not been checked in play.
If you hear normal zombie noises in a room with no `Randomizing room` line, note the room and its
bank from the audit.
