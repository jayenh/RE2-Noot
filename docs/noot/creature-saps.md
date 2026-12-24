# Creature saps

Which `enemyNN.sap` each non-boss creature is taken to use, as returned by
`GetEnemySapNumber`. Zombies are in [sounds.md](sounds.md), bosses in
[boss-sounds.md](boss-sounds.md).

**Nothing here has been checked in the game.** **Confirmed** means the code already had the
number, or the Christmas skin of this creature replaces that sap. **Unconfirmed** is a guess.

| Creature | ID | Bank | Sap | Status | Basis |
|---|---|---|---|---|---|
| Dog | 0x20 | 12 | `enemy06` | confirmed | `[XMAS] Pingu`, `[XMAS] Reindeer` |
| Crow | 0x21 | 13 | `enemy07` | confirmed | `[XMAS] Robin` |
| Licker (red) | 0x22 | 51 | `enemy09` | confirmed | Already in the code |
| Alligator | 0x23 | none | `enemy17` | unconfirmed | Sound files for 28 slots; unused number |
| Licker (grey) | 0x24 | 14 | `enemy08` | confirmed | Already in the code |
| Spider | 0x25 | 16 | `enemy11` | confirmed | `[XMAS] Turkey` |
| Baby Spider | 0x26 | 16 | `enemy11` | unconfirmed | Same bank as Spider |
| Cockroach | 0x29 | 15 | `enemy10` | unconfirmed | No sound files; unused number between banks 14 and 16 |
| Arms | 0x2D | 17 | `enemy15` | unconfirmed | Sound files for 28 slots; unused number |
| Ivy | 0x2E | 19 | `enemy13` | confirmed | Already in the code |
| Vines | 0x2F | none | `enemy14` | unconfirmed | `[XMAS] Elf 1` writes `enemy13` and `enemy14` |
| Purple Ivy | 0x39 | 48 | `enemy13` | confirmed | Already in the code |
| Moth | 0x3A | 23 | `enemy18` | confirmed | `[XMAS] Fairy` |

## Unconfirmed saps

These apply only to `[NOOT]` skins, so other skins behave as before. A `[NOOT]` skin writes
only its files for that number. Arms and Alligator have Pingu sound files for 28 slots, see
[arms-alligator-sounds.md](arms-alligator-sounds.md). The numbers 10, 15 and 17 are placeholders
that no other enemy uses; check them against the game's sap files when you can.

`[NOOT] Pingu Vines` now writes `enemy14`; its `enemy13` files are written by the Ivy skin,
which is identical for that sap.

As for every skin, a slot the game's sap does not have is skipped and logged.
