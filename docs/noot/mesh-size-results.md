# Mesh size results: Birkin, Alligator and Ivy

The `[NOOT]` Birkin, Alligator and Ivy skins were regenerated with the [mesh size budget](mesh-size-budget.md),
so that each mesh is no bigger than its Christmas reference EMD. This page records the sizes before and
after, for comparison with the in-game freeze tests.

Sizes are the mesh section's bytes, as in the [validation report](boss-emd-validation-report.md).
"Under" means the new mesh is smaller than the reference, "over" means it is bigger.

| Skin | Old mesh bytes | New mesh bytes | Christmas reference bytes | Under or over |
|---|---|---|---|---|
| Birkin 1 | 64028 | 45108 | 45876 | Under by 768 |
| Birkin 2 | 61996 | 43140 | 43148 | Under by 8 |
| Birkin 4 | 75828 | 42380 | 43828 | Under by 1448 |
| Birkin 5 | 75668 | 55476 | 56156 | Under by 680 |
| Alligator (EM023.EMD) | 39612 | 35596 | 91620 | Under by 56024 |
| Ivy (EM02E.EMD) | 70852 | 29620 | 31084 | Under by 1464 |
| Ivy (EM039.EMD) | 70852 | 29620 | 31084 | Under by 1464 |

Birkin 3 has no `[NOOT]` skin, so it is not in the table.

## Not tried in the game

These numbers come from the build scripts and the validator. **This has not been tried in the game.**
The next step is to play the same Birkin scene with the new build, and compare it with the freeze
seen before the change.

## Other mesh size warnings

The validation report still has a mesh size warning for these skins. They were not changed by this work:

- G Adult (EM028.EMD): 67940 bytes against a reference of 37564
- G Embryo (EM027.EMD): 48548 bytes against a reference of 8380
- G5 (EM036.EMD): 85452 bytes against a reference of 46980
- G5 Tentacle (EM037.EMD): 46572 bytes against a reference of 3660
- Tyrant 2 (EM02B.EMD): 64836 bytes against a reference of 37172
- Tyrant 3 (EM02C.EMD): 93196 bytes against a reference of 7020
