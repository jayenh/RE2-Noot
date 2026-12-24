# Brad's zombie sounds

Brad's zombie is enemy ID `0x11` (17, `Re2EnemyIds.ZombieBrad`) and uses sound bank 1.

## Sap number

In Noot mode Brad uses `enemy37.sap` (`GetNootSapNumber`). With the mode off he has no sap
number (0), as before.

**This number is inferred and has not been checked in the game.** The banks the code already
maps (9, 45, 46 and 47, to saps 50, 52, 5 and 4) follow no formula. The only other clue is
that bank 5 uses `enemy41.sap`, so bank 1 is taken to be four below it. To check it, play a
Noot mode seed and listen to Brad. If another enemy has Pingu sounds instead, or Brad does
not, the number is wrong. If the game has no `enemy37.sap`, the log says so and nothing is
written.

## Which clips

Brad takes the sounds of his `[NOOT]` skin, or of another `[NOOT]` zombie skin if his has
none or no folder has `EM011.EMD`. The folder's `enemy37_i` files are used if it has any (the
shipped one does; see [zombie-sound-coverage.md](zombie-sound-coverage.md)). Otherwise the
folder's `enemy50_i` files (then 52, 4, 5) are written into the same slots of `enemy37.sap`.

## Slot guard

A sound file whose slot index is at or beyond the number of slots in the sap is skipped, and
the log says so once for that sap. This applies to every skin, in and out of Noot mode.
