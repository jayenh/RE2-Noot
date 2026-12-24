# Noot known gaps

These IDs have no reference EMD in the repository (see "No reference model" in
`enemy-inventory.md`), so they have no Pingu skin and keep their normal look. The same list
is in `tools/noot/known-gaps.txt`, which the tests read.

| ID | Name |
|---|---|
| 0x26 | Baby spider |
| 0x29 | Cockroach |
| 0x32 | Birkin 3 |
| 0x3B | Maggots |


## Birkin 3 (0x32)

The repository has no target model or skeleton for it, so the boss build cannot make one. What
is missing:

- `EM032.EMD`, a model for 0x32 with its skeleton, animations and mesh. Neither the Christmas
  nor the Noot datapack has one, and no other ID's model is known to share its skeleton.
- `EM032.TIM`, the texture for that model, which sets the size and palettes of Pingu's.

With those files, it also needs a plan for 0x32 in `tools/NootFit/BossPlan.cs`, a line in both
`tools/noot/build-bosses` scripts, and 0x32 removed from `tools/noot/known-gaps.txt`.
