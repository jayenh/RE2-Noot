# Room zombie sound bank audit

Rooms the randomiser leaves alone keep the sound bank their script gives each zombie. This mode
of [NootSoundAudit](sound-audit.md) reads every room of your game install and lists the banks the
zombies really use. It changes nothing in the install.

## Running it on Windows

From the repository folder, with the setup described in [sound-audit.md](sound-audit.md):

```powershell
dotnet run --project tools/NootSoundAudit -- --game-dir "C:\path\to\Resident Evil 2" --room-banks --out room-banks.md
```

`--room-banks` needs `--game-dir`. Without `--out` the table is printed instead. It reads
`Pl0\Rdt` (Leon) and `Pl1\Rdt` (Claire), from the `data` folder of the install, then from the
install itself.

## Reading the table

- There is one row per zombie type, Brad included. `none` means no room uses that type.
- **Sound banks** lists each bank with its number of `SceEmSet` opcodes.
- **NO SAP** means no [NOOT] zombie skin writes a sap for that bank, so those zombies can make
  normal zombie noises. Bank 0 is muted and never marked.
- Noot mode changes bank 5 to bank 9 in every room, so a marked bank 5 is not heard there.
- **Example rooms** shows up to 5 rooms for each bank, such as `100 Leon` for `ROOM1000.RDT`.
- A room's script holds both scenarios, so A and B are both counted but not told apart. A zombie
  set in more than one branch of a script counts once per opcode.
- Rooms that could not be read are named below the table.
