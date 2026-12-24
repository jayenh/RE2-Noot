# Noot Noot mode override check

A check that `NootNootMode` overrides the whole Enemy Skins selection (GitHub issue #60).
The behaviour itself is described in `mode.md`.
Since GitHub issue #65 the bosses also need `NootNootBosses`, see `bosses-mode.md`.

## Verified

The tests are in `biorand-cli.Tests/NootModeTests.cs`.

- With the shipped skins, every creature ID (0x10 to 0x3F) that has a `[NOOT]` skin gets
  Pingu in each of these cases: random enemy skins off, no skins ticked, only non-Noot
  skins ticked, and everything ticked.
- The dog gets `[XMAS] Pingu`, and all 12 of its sounds come from that folder.
- Story characters (0x40 and up) are chosen as they are with the mode off.
- With the mode off, a fixed seed gives the same choices and the same files as before.

These tests read the randomiser's log and the files it writes. Nothing was checked in the
game.

## Fixed

- The dog got `[NOOT] Pingu Quadruped` instead of `[XMAS] Pingu`. The two folders held
  identical files when checked, so this changes which folder is used, not how the dog looks
  or sounds.
- A story character skin with sounds for a creature's sound bank could write it first, and
  the creature's Pingu sounds were then skipped. None of the shipped skins did this; it
  needed an added datapack.
