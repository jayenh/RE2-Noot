# Boss EMD and TIM validation report

Made by `NootRender --validate-bosses`; see [the validator](boss-emd-validator.md).

13 passed, 0 failed, 1 with no skin.

**No error points at a fitter bug.** The structural EMD and TIM problems that these checks look for are ruled out as the cause of the graphics freeze; see [the boss fitter](boss-fitter.md#validator-findings).

| Skin | Result | Errors | Warnings | Unexpected differences | Mesh bytes (ours / reference / difference) |
|---|---|---|---|---|---|
| Birkin 1 | PASS | 0 | 1 | 0 | 64028 / 45876 / +18152 |
| Birkin 2 | PASS | 0 | 1 | 0 | 61996 / 43148 / +18848 |
| Birkin 4 | PASS | 0 | 1 | 0 | 75828 / 43828 / +32000 |
| Birkin 5 | PASS | 0 | 1 | 0 | 75668 / 56156 / +19512 |
| Birkin 3 | NO SKIN | 0 | 0 | 0 | - |
| G Adult | PASS | 0 | 1 | 0 | 67940 / 37564 / +30376 |
| G Embryo | PASS | 0 | 1 | 0 | 48548 / 8380 / +40168 |
| G5 | PASS | 0 | 1 | 0 | 85452 / 46980 / +38472 |
| G5 Tentacle | PASS | 0 | 1 | 0 | 46572 / 3660 / +42912 |
| Tyrant 1 | PASS | 0 | 0 | 0 | 54076 / 60148 / -6072 |
| Tyrant 2 | PASS | 0 | 1 | 0 | 64836 / 37172 / +27664 |
| Tyrant 3 | PASS | 0 | 1 | 0 | 93196 / 7020 / +86176 |
| Alligator | PASS | 0 | 0 | 0 | 39612 / 91620 / -52008 |
| Ivy | PASS | 0 | 2 | 0 | EM02E.EMD: 70852 / 31084 / +39768<br>EM039.EMD: 70852 / 31084 / +39768 |

## Birkin 1: PASS

- Warning: EM030.EMD: mesh size 64028 bytes > reference 45876 (+39.6%)

### Reference comparison

- mesh: bytes is 64028, and 45876 in the reference.
- mesh part 0: vertices is 36, and 18 in the reference.
- mesh part 0: triangles is 32, and 6 in the reference.
- mesh part 0: quads is 0, and 13 in the reference.
- mesh part 1: vertices is 43, and 25 in the reference.
- mesh part 1: triangles is 32, and 30 in the reference.
- mesh part 1: quads is 0, and 8 in the reference.
- mesh part 2: vertices is 134, and 98 in the reference.
- mesh part 2: triangles is 64, and 108 in the reference.
- mesh part 2: quads is 0, and 42 in the reference.
- mesh part 3: vertices is 391, and 201 in the reference.
- mesh part 3: triangles is 372, and 342 in the reference.
- mesh part 3: quads is 0, and 23 in the reference.
- mesh part 4: vertices is 111, and 99 in the reference.
- mesh part 4: triangles is 20, and 90 in the reference.
- mesh part 4: quads is 0, and 52 in the reference.
- mesh part 5: vertices is 51, and 28 in the reference.
- mesh part 5: quads is 0, and 5 in the reference.
- mesh part 6: vertices is 89, and 69 in the reference.
- mesh part 6: triangles is 36, and 48 in the reference.
- mesh part 6: quads is 0, and 43 in the reference.
- mesh part 7: vertices is 45, and 23 in the reference.
- mesh part 7: triangles is 40, and 24 in the reference.
- mesh part 7: quads is 0, and 9 in the reference.
- mesh part 8: vertices is 46, and 18 in the reference.
- mesh part 8: triangles is 52, and 0 in the reference.
- mesh part 8: quads is 0, and 14 in the reference.
- mesh part 9: vertices is 36, and 26 in the reference.
- mesh part 9: triangles is 16, and 10 in the reference.
- mesh part 9: quads is 0, and 19 in the reference.
- mesh part 10: vertices is 32, and 19 in the reference.
- mesh part 10: triangles is 22, and 6 in the reference.
- mesh part 10: quads is 0, and 14 in the reference.
- mesh part 11: vertices is 50, and 32 in the reference.
- mesh part 11: triangles is 32, and 14 in the reference.
- mesh part 11: quads is 0, and 22 in the reference.
- mesh part 12: vertices is 212, and 16 in the reference.
- mesh part 12: triangles is 384, and 4 in the reference.
- mesh part 12: quads is 0, and 12 in the reference.
- mesh part 13: vertices is 32, and 19 in the reference.
- mesh part 13: triangles is 22, and 6 in the reference.
- mesh part 13: quads is 0, and 14 in the reference.
- mesh part 14: vertices is 37, and 19 in the reference.
- mesh part 14: triangles is 32, and 8 in the reference.
- mesh part 14: quads is 0, and 12 in the reference.
- mesh part 15: vertices is 212, and 16 in the reference.
- mesh part 15: triangles is 384, and 4 in the reference.
- mesh part 15: quads is 0, and 12 in the reference.
- mesh part 16: vertices is 65, and 47 in the reference.
- mesh part 16: triangles is 32, and 56 in the reference.
- mesh part 16: quads is 0, and 17 in the reference.
- mesh part 17: vertices is 53, and 36 in the reference.
- mesh part 17: triangles is 30, and 0 in the reference.
- mesh part 17: quads is 0, and 32 in the reference.
- mesh part 18: vertices is 42, and 24 in the reference.
- mesh part 18: triangles is 30, and 0 in the reference.
- mesh part 18: quads is 0, and 22 in the reference.

## Birkin 2: PASS

- Warning: EM031.EMD: mesh size 61996 bytes > reference 43148 (+43.7%)

### Reference comparison

- mesh: bytes is 61996, and 43148 in the reference.
- mesh part 0: vertices is 36, and 18 in the reference.
- mesh part 0: triangles is 32, and 6 in the reference.
- mesh part 0: quads is 0, and 13 in the reference.
- mesh part 1: vertices is 94, and 76 in the reference.
- mesh part 1: triangles is 32, and 80 in the reference.
- mesh part 1: quads is 0, and 30 in the reference.
- mesh part 2: vertices is 171, and 135 in the reference.
- mesh part 2: triangles is 64, and 222 in the reference.
- mesh part 2: quads is 0, and 21 in the reference.
- mesh part 3: vertices is 238, and 48 in the reference.
- mesh part 3: triangles is 372, and 56 in the reference.
- mesh part 3: quads is 0, and 14 in the reference.
- mesh part 4: vertices is 117, and 95 in the reference.
- mesh part 4: triangles is 40, and 76 in the reference.
- mesh part 4: quads is 0, and 55 in the reference.
- mesh part 5: vertices is 84, and 61 in the reference.
- mesh part 5: triangles is 42, and 58 in the reference.
- mesh part 5: quads is 0, and 30 in the reference.
- mesh part 6: vertices is 25, and 8 in the reference.
- mesh part 6: triangles is 30, and 6 in the reference.
- mesh part 6: quads is 0, and 3 in the reference.
- mesh part 7: vertices is 25, and 8 in the reference.
- mesh part 7: triangles is 30, and 6 in the reference.
- mesh part 7: quads is 0, and 3 in the reference.
- mesh part 8: vertices is 28, and 11 in the reference.
- mesh part 8: triangles is 30, and 6 in the reference.
- mesh part 8: quads is 0, and 6 in the reference.
- mesh part 9: vertices is 58, and 39 in the reference.
- mesh part 9: triangles is 34, and 40 in the reference.
- mesh part 9: quads is 0, and 17 in the reference.
- mesh part 10: vertices is 46, and 18 in the reference.
- mesh part 10: triangles is 52, and 18 in the reference.
- mesh part 10: quads is 0, and 7 in the reference.
- mesh part 11: vertices is 35, and 25 in the reference.
- mesh part 11: triangles is 16, and 10 in the reference.
- mesh part 11: quads is 0, and 18 in the reference.
- mesh part 12: vertices is 50, and 37 in the reference.
- mesh part 12: triangles is 22, and 6 in the reference.
- mesh part 12: quads is 0, and 32 in the reference.
- mesh part 13: vertices is 39, and 21 in the reference.
- mesh part 13: triangles is 32, and 25 in the reference.
- mesh part 13: quads is 0, and 6 in the reference.
- mesh part 14: vertices is 212, and 16 in the reference.
- mesh part 14: triangles is 384, and 4 in the reference.
- mesh part 14: quads is 0, and 12 in the reference.
- mesh part 15: vertices is 44, and 31 in the reference.
- mesh part 15: triangles is 22, and 6 in the reference.
- mesh part 15: quads is 0, and 26 in the reference.
- mesh part 16: vertices is 39, and 21 in the reference.
- mesh part 16: triangles is 32, and 25 in the reference.
- mesh part 16: quads is 0, and 6 in the reference.
- mesh part 17: vertices is 212, and 16 in the reference.
- mesh part 17: triangles is 384, and 4 in the reference.
- mesh part 17: quads is 0, and 12 in the reference.

## Birkin 4: PASS

- Warning: EM033.EMD: mesh size 75828 bytes > reference 43828 (+73.0%)

### Reference comparison

- mesh: bytes is 75828, and 43828 in the reference.
- mesh part 0: vertices is 42, and 24 in the reference.
- mesh part 0: triangles is 32, and 24 in the reference.
- mesh part 0: quads is 0, and 10 in the reference.
- mesh part 1: vertices is 39, and 21 in the reference.
- mesh part 1: triangles is 32, and 18 in the reference.
- mesh part 1: quads is 0, and 10 in the reference.
- mesh part 2: vertices is 108, and 72 in the reference.
- mesh part 2: triangles is 64, and 96 in the reference.
- mesh part 2: quads is 0, and 22 in the reference.
- mesh part 3: vertices is 248, and 58 in the reference.
- mesh part 3: triangles is 372, and 79 in the reference.
- mesh part 3: quads is 0, and 12 in the reference.
- mesh part 4: vertices is 65, and 43 in the reference.
- mesh part 4: triangles is 40, and 26 in the reference.
- mesh part 4: quads is 0, and 28 in the reference.
- mesh part 5: vertices is 46, and 17 in the reference.
- mesh part 5: triangles is 54, and 14 in the reference.
- mesh part 5: quads is 0, and 7 in the reference.
- mesh part 6: vertices is 40, and 20 in the reference.
- mesh part 6: triangles is 36, and 18 in the reference.
- mesh part 6: quads is 0, and 9 in the reference.
- mesh part 7: vertices is 62, and 43 in the reference.
- mesh part 7: triangles is 34, and 26 in the reference.
- mesh part 7: quads is 0, and 28 in the reference.
- mesh part 8: vertices is 47, and 17 in the reference.
- mesh part 8: triangles is 56, and 14 in the reference.
- mesh part 8: quads is 0, and 7 in the reference.
- mesh part 9: vertices is 45, and 25 in the reference.
- mesh part 9: triangles is 36, and 22 in the reference.
- mesh part 9: quads is 0, and 12 in the reference.
- mesh part 10: vertices is 41, and 29 in the reference.
- mesh part 10: triangles is 20, and 12 in the reference.
- mesh part 10: quads is 0, and 19 in the reference.
- mesh part 11: vertices is 111, and 95 in the reference.
- mesh part 11: triangles is 28, and 64 in the reference.
- mesh part 11: quads is 0, and 61 in the reference.
- mesh part 12: vertices is 51, and 30 in the reference.
- mesh part 12: triangles is 38, and 32 in the reference.
- mesh part 12: quads is 0, and 12 in the reference.
- mesh part 13: vertices is 36, and 18 in the reference.
- mesh part 13: triangles is 32, and 22 in the reference.
- mesh part 13: quads is 0, and 5 in the reference.
- mesh part 14: vertices is 28, and 11 in the reference.
- mesh part 14: triangles is 30, and 6 in the reference.
- mesh part 14: quads is 0, and 6 in the reference.
- mesh part 15: vertices is 25, and 8 in the reference.
- mesh part 15: triangles is 30, and 6 in the reference.
- mesh part 15: quads is 0, and 3 in the reference.
- mesh part 16: vertices is 25, and 8 in the reference.
- mesh part 16: triangles is 30, and 6 in the reference.
- mesh part 16: quads is 0, and 3 in the reference.
- mesh part 17: vertices is 36, and 24 in the reference.
- mesh part 17: triangles is 20, and 23 in the reference.
- mesh part 17: quads is 0, and 9 in the reference.
- mesh part 18: vertices is 53, and 32 in the reference.
- mesh part 18: triangles is 38, and 22 in the reference.
- mesh part 18: quads is 0, and 19 in the reference.
- mesh part 19: vertices is 38, and 18 in the reference.
- mesh part 19: triangles is 36, and 22 in the reference.
- mesh part 19: quads is 0, and 5 in the reference.
- mesh part 20: vertices is 28, and 11 in the reference.
- mesh part 20: triangles is 30, and 6 in the reference.
- mesh part 20: quads is 0, and 6 in the reference.
- mesh part 21: vertices is 25, and 8 in the reference.
- mesh part 21: triangles is 30, and 6 in the reference.
- mesh part 21: quads is 0, and 3 in the reference.
- mesh part 22: vertices is 25, and 8 in the reference.
- mesh part 22: triangles is 30, and 6 in the reference.
- mesh part 22: quads is 0, and 3 in the reference.
- mesh part 23: vertices is 46, and 33 in the reference.
- mesh part 23: triangles is 22, and 34 in the reference.
- mesh part 23: quads is 0, and 13 in the reference.
- mesh part 24: vertices is 43, and 25 in the reference.
- mesh part 24: triangles is 32, and 25 in the reference.
- mesh part 24: quads is 0, and 10 in the reference.
- mesh part 25: vertices is 212, and 16 in the reference.
- mesh part 25: triangles is 384, and 4 in the reference.
- mesh part 25: quads is 0, and 12 in the reference.
- mesh part 26: vertices is 46, and 33 in the reference.
- mesh part 26: triangles is 22, and 34 in the reference.
- mesh part 26: quads is 0, and 13 in the reference.
- mesh part 27: vertices is 43, and 25 in the reference.
- mesh part 27: triangles is 32, and 25 in the reference.
- mesh part 27: quads is 0, and 10 in the reference.
- mesh part 28: vertices is 212, and 16 in the reference.
- mesh part 28: triangles is 384, and 4 in the reference.
- mesh part 28: quads is 0, and 12 in the reference.

## Birkin 5: PASS

- Warning: EM034.EMD: mesh size 75668 bytes > reference 56156 (+34.7%)

### Reference comparison

- mesh: bytes is 75668, and 56156 in the reference.
- mesh part 0: vertices is 53, and 35 in the reference.
- mesh part 0: triangles is 32, and 50 in the reference.
- mesh part 0: quads is 0, and 8 in the reference.
- mesh part 1: vertices is 51, and 33 in the reference.
- mesh part 1: triangles is 32, and 36 in the reference.
- mesh part 1: quads is 0, and 13 in the reference.
- mesh part 2: vertices is 41, and 23 in the reference.
- mesh part 2: triangles is 32, and 31 in the reference.
- mesh part 2: quads is 0, and 5 in the reference.
- mesh part 3: vertices is 36, and 18 in the reference.
- mesh part 3: triangles is 32, and 6 in the reference.
- mesh part 3: quads is 0, and 12 in the reference.
- mesh part 4: vertices is 220, and 24 in the reference.
- mesh part 4: triangles is 384, and 18 in the reference.
- mesh part 4: quads is 0, and 9 in the reference.
- mesh part 5: vertices is 54, and 36 in the reference.
- mesh part 5: triangles is 32, and 44 in the reference.
- mesh part 5: quads is 0, and 12 in the reference.
- mesh part 6: vertices is 41, and 23 in the reference.
- mesh part 6: triangles is 32, and 31 in the reference.
- mesh part 6: quads is 0, and 5 in the reference.
- mesh part 7: vertices is 36, and 18 in the reference.
- mesh part 7: triangles is 32, and 6 in the reference.
- mesh part 7: quads is 0, and 12 in the reference.
- mesh part 8: vertices is 220, and 24 in the reference.
- mesh part 8: triangles is 384, and 18 in the reference.
- mesh part 8: quads is 0, and 9 in the reference.
- mesh part 9: vertices is 40, and 22 in the reference.
- mesh part 9: triangles is 32, and 20 in the reference.
- mesh part 9: quads is 0, and 10 in the reference.
- mesh part 10: vertices is 261, and 225 in the reference.
- mesh part 10: triangles is 64, and 248 in the reference.
- mesh part 10: quads is 0, and 99 in the reference.
- mesh part 11: vertices is 57, and 34 in the reference.
- mesh part 11: triangles is 42, and 25 in the reference.
- mesh part 11: quads is 0, and 18 in the reference.
- mesh part 12: vertices is 59, and 32 in the reference.
- mesh part 12: triangles is 50, and 22 in the reference.
- mesh part 12: quads is 0, and 19 in the reference.
- mesh part 13: vertices is 34, and 24 in the reference.
- mesh part 13: triangles is 16, and 14 in the reference.
- mesh part 13: quads is 0, and 15 in the reference.
- mesh part 14: vertices is 34, and 24 in the reference.
- mesh part 14: triangles is 16, and 18 in the reference.
- mesh part 14: quads is 0, and 9 in the reference.
- mesh part 15: vertices is 50, and 31 in the reference.
- mesh part 15: triangles is 34, and 14 in the reference.
- mesh part 15: quads is 0, and 22 in the reference.
- mesh part 16: vertices is 121, and 95 in the reference.
- mesh part 16: triangles is 48, and 64 in the reference.
- mesh part 16: quads is 0, and 61 in the reference.
- mesh part 17: vertices is 59, and 32 in the reference.
- mesh part 17: triangles is 50, and 22 in the reference.
- mesh part 17: quads is 0, and 19 in the reference.
- mesh part 18: vertices is 34, and 24 in the reference.
- mesh part 18: triangles is 16, and 14 in the reference.
- mesh part 18: quads is 0, and 15 in the reference.
- mesh part 19: vertices is 34, and 24 in the reference.
- mesh part 19: triangles is 16, and 18 in the reference.
- mesh part 19: quads is 0, and 9 in the reference.
- mesh part 20: vertices is 62, and 39 in the reference.
- mesh part 20: triangles is 42, and 30 in the reference.
- mesh part 20: quads is 0, and 22 in the reference.
- mesh part 21: vertices is 45, and 18 in the reference.
- mesh part 21: triangles is 50, and 18 in the reference.
- mesh part 21: quads is 0, and 7 in the reference.
- mesh part 22: vertices is 39, and 29 in the reference.
- mesh part 22: triangles is 16, and 24 in the reference.
- mesh part 22: quads is 0, and 15 in the reference.
- mesh part 23: vertices is 62, and 39 in the reference.
- mesh part 23: triangles is 42, and 30 in the reference.
- mesh part 23: quads is 0, and 22 in the reference.
- mesh part 24: vertices is 45, and 18 in the reference.
- mesh part 24: triangles is 50, and 18 in the reference.
- mesh part 24: quads is 0, and 7 in the reference.
- mesh part 25: vertices is 36, and 26 in the reference.
- mesh part 25: triangles is 16, and 26 in the reference.
- mesh part 25: quads is 0, and 11 in the reference.
- mesh part 26: vertices is 251, and 61 in the reference.
- mesh part 26: triangles is 372, and 76 in the reference.
- mesh part 26: quads is 0, and 21 in the reference.

## Birkin 3: NO SKIN

There is no skin folder, so nothing was checked; see [known gaps](known-gaps.md).

## G Adult: PASS

- Warning: EM028.EMD: mesh size 67940 bytes > reference 37564 (+80.9%)

### Reference comparison

- mesh: bytes is 67940, and 37564 in the reference.
- mesh part 0: vertices is 51, and 33 in the reference.
- mesh part 0: triangles is 32, and 28 in the reference.
- mesh part 0: quads is 0, and 17 in the reference.
- mesh part 1: vertices is 192, and 156 in the reference.
- mesh part 1: triangles is 64, and 160 in the reference.
- mesh part 1: quads is 0, and 74 in the reference.
- mesh part 2: vertices is 242, and 52 in the reference.
- mesh part 2: triangles is 372, and 13 in the reference.
- mesh part 2: quads is 0, and 36 in the reference.
- mesh part 3: vertices is 16, and 3 in the reference.
- mesh part 3: triangles is 22, and 2 in the reference.
- mesh part 4: vertices is 83, and 70 in the reference.
- mesh part 4: triangles is 22, and 72 in the reference.
- mesh part 4: quads is 0, and 30 in the reference.
- mesh part 5: vertices is 62, and 39 in the reference.
- mesh part 5: triangles is 42, and 30 in the reference.
- mesh part 5: quads is 0, and 22 in the reference.
- mesh part 6: vertices is 45, and 18 in the reference.
- mesh part 6: triangles is 50, and 18 in the reference.
- mesh part 6: quads is 0, and 7 in the reference.
- mesh part 7: vertices is 35, and 25 in the reference.
- mesh part 7: triangles is 16, and 8 in the reference.
- mesh part 7: quads is 0, and 19 in the reference.
- mesh part 8: vertices is 37, and 27 in the reference.
- mesh part 8: triangles is 16, and 12 in the reference.
- mesh part 8: quads is 0, and 17 in the reference.
- mesh part 9: vertices is 63, and 40 in the reference.
- mesh part 9: triangles is 42, and 30 in the reference.
- mesh part 9: quads is 0, and 23 in the reference.
- mesh part 10: vertices is 47, and 18 in the reference.
- mesh part 10: triangles is 54, and 18 in the reference.
- mesh part 10: quads is 0, and 7 in the reference.
- mesh part 11: vertices is 50, and 26 in the reference.
- mesh part 11: triangles is 44, and 12 in the reference.
- mesh part 11: quads is 0, and 18 in the reference.
- mesh part 12: vertices is 31, and 21 in the reference.
- mesh part 12: triangles is 16, and 22 in the reference.
- mesh part 12: quads is 0, and 6 in the reference.
- mesh part 13: vertices is 45, and 27 in the reference.
- mesh part 13: triangles is 32, and 18 in the reference.
- mesh part 13: quads is 0, and 15 in the reference.
- mesh part 14: vertices is 39, and 21 in the reference.
- mesh part 14: triangles is 32, and 25 in the reference.
- mesh part 14: quads is 0, and 6 in the reference.
- mesh part 15: vertices is 212, and 16 in the reference.
- mesh part 15: triangles is 384, and 0 in the reference.
- mesh part 15: quads is 0, and 14 in the reference.
- mesh part 16: vertices is 68, and 50 in the reference.
- mesh part 16: triangles is 32, and 38 in the reference.
- mesh part 16: quads is 0, and 26 in the reference.
- mesh part 17: vertices is 208, and 12 in the reference.
- mesh part 17: triangles is 384, and 0 in the reference.
- mesh part 17: quads is 0, and 9 in the reference.
- mesh part 18: vertices is 34, and 16 in the reference.
- mesh part 18: triangles is 32, and 5 in the reference.
- mesh part 18: quads is 0, and 10 in the reference.
- mesh part 19: vertices is 30, and 12 in the reference.
- mesh part 19: triangles is 32, and 10 in the reference.
- mesh part 19: quads is 0, and 5 in the reference.
- mesh part 20: vertices is 29, and 11 in the reference.
- mesh part 20: triangles is 32, and 6 in the reference.
- mesh part 20: quads is 0, and 6 in the reference.
- mesh part 21: vertices is 29, and 11 in the reference.
- mesh part 21: triangles is 32, and 6 in the reference.
- mesh part 21: quads is 0, and 6 in the reference.
- mesh part 22: vertices is 24, and 6 in the reference.
- mesh part 22: triangles is 32, and 6 in the reference.
- mesh part 22: quads is 0, and 1 in the reference.

## G Embryo: PASS

- Warning: EM027.EMD: mesh size 48548 bytes > reference 8380 (+479.3%)

### Reference comparison

- mesh: bytes is 48548, and 8380 in the reference.
- mesh part 0: vertices is 13, and 12 in the reference.
- mesh part 0: triangles is 22, and 3 in the reference.
- mesh part 0: quads is 0, and 2 in the reference.
- mesh part 1: vertices is 13, and 12 in the reference.
- mesh part 1: triangles is 22, and 3 in the reference.
- mesh part 1: quads is 0, and 2 in the reference.
- mesh part 2: vertices is 634, and 90 in the reference.
- mesh part 2: triangles is 1232, and 152 in the reference.
- mesh part 2: quads is 0, and 7 in the reference.
- mesh part 3: vertices is 13, and 12 in the reference.
- mesh part 3: triangles is 22, and 3 in the reference.
- mesh part 3: quads is 0, and 2 in the reference.
- mesh part 4: vertices is 13, and 12 in the reference.
- mesh part 4: triangles is 22, and 3 in the reference.
- mesh part 4: quads is 0, and 2 in the reference.
- mesh part 5: vertices is 13, and 12 in the reference.
- mesh part 5: triangles is 22, and 3 in the reference.
- mesh part 5: quads is 0, and 2 in the reference.
- mesh part 6: vertices is 13, and 12 in the reference.
- mesh part 6: triangles is 22, and 3 in the reference.
- mesh part 6: quads is 0, and 2 in the reference.
- mesh part 7: vertices is 13, and 12 in the reference.
- mesh part 7: triangles is 22, and 3 in the reference.
- mesh part 7: quads is 0, and 2 in the reference.
- mesh part 8: vertices is 13, and 12 in the reference.
- mesh part 8: triangles is 22, and 3 in the reference.
- mesh part 8: quads is 0, and 2 in the reference.
- mesh part 9: vertices is 13, and 12 in the reference.
- mesh part 9: triangles is 22, and 3 in the reference.
- mesh part 9: quads is 0, and 2 in the reference.

## G5: PASS

- Warning: EM036.EMD: mesh size 85452 bytes > reference 46980 (+81.9%)

### Reference comparison

- mesh: bytes is 85452, and 46980 in the reference.
- mesh part 0: vertices is 815, and 272 in the reference.
- mesh part 0: triangles is 1114, and 226 in the reference.
- mesh part 0: quads is 0, and 134 in the reference.
- mesh part 1: vertices is 17, and 4 in the reference.
- mesh part 1: triangles is 22, and 0 in the reference.
- mesh part 1: quads is 0, and 1 in the reference.
- mesh part 2: vertices is 871, and 635 in the reference.
- mesh part 2: triangles is 442, and 248 in the reference.
- mesh part 2: quads is 0, and 467 in the reference.
- mesh part 3: vertices is 653, and 28 in the reference.
- mesh part 3: triangles is 32, and 26 in the reference.
- mesh part 4: vertices is 648, and 4 in the reference.
- mesh part 4: triangles is 22, and 0 in the reference.
- mesh part 4: quads is 0, and 1 in the reference.
- mesh part 5: vertices is 648, and 4 in the reference.
- mesh part 5: triangles is 22, and 0 in the reference.
- mesh part 5: quads is 0, and 1 in the reference.
- mesh part 6: vertices is 648, and 4 in the reference.
- mesh part 6: triangles is 22, and 0 in the reference.
- mesh part 6: quads is 0, and 1 in the reference.

## G5 Tentacle: PASS

- Warning: EM037.EMD: mesh size 46572 bytes > reference 3660 (+1172.5%)

### Reference comparison

- mesh: bytes is 46572, and 3660 in the reference.
- mesh part 0: vertices is 36, and 66 in the reference.
- mesh part 0: triangles is 64, and 5 in the reference.
- mesh part 0: quads is 0, and 60 in the reference.
- mesh part 1: vertices is 36, and 4 in the reference.
- mesh part 1: triangles is 64, and 0 in the reference.
- mesh part 1: quads is 0, and 1 in the reference.
- mesh part 2: vertices is 18, and 4 in the reference.
- mesh part 2: triangles is 32, and 0 in the reference.
- mesh part 2: quads is 0, and 1 in the reference.
- mesh part 3: vertices is 634, and 4 in the reference.
- mesh part 3: triangles is 1232, and 0 in the reference.
- mesh part 3: quads is 0, and 1 in the reference.

## Tyrant 1: PASS

No errors or warnings from the structure and TIM checks.

### Reference comparison

- mesh: bytes is 54076, and 60148 in the reference.
- mesh part 0: vertices is 13, and 5 in the reference.
- mesh part 0: triangles is 22, and 6 in the reference.
- mesh part 1: vertices is 13, and 27 in the reference.
- mesh part 1: triangles is 22, and 46 in the reference.
- mesh part 2: vertices is 18, and 20 in the reference.
- mesh part 2: triangles is 32, and 34 in the reference.
- mesh part 3: vertices is 196, and 23 in the reference.
- mesh part 3: triangles is 384, and 42 in the reference.
- mesh part 4: vertices is 13, and 27 in the reference.
- mesh part 4: triangles is 22, and 46 in the reference.
- mesh part 5: vertices is 18, and 20 in the reference.
- mesh part 5: triangles is 32, and 34 in the reference.
- mesh part 6: vertices is 196, and 23 in the reference.
- mesh part 6: triangles is 384, and 42 in the reference.
- mesh part 7: vertices is 13, and 5 in the reference.
- mesh part 7: triangles is 22, and 6 in the reference.
- mesh part 8: vertices is 36, and 92 in the reference.
- mesh part 8: triangles is 64, and 176 in the reference.
- mesh part 9: vertices is 190, and 872 in the reference.
- mesh part 9: triangles is 372, and 924 in the reference.
- mesh part 10: vertices is 22, and 31 in the reference.
- mesh part 10: triangles is 40, and 58 in the reference.
- mesh part 11: vertices is 30, and 17 in the reference.
- mesh part 11: triangles is 56, and 30 in the reference.
- mesh part 12: vertices is 10, and 26 in the reference.
- mesh part 12: triangles is 16, and 48 in the reference.
- mesh part 13: vertices is 22, and 31 in the reference.
- mesh part 13: triangles is 40, and 58 in the reference.
- mesh part 14: vertices is 30, and 17 in the reference.
- mesh part 14: triangles is 56, and 30 in the reference.
- mesh part 15: vertices is 10, and 26 in the reference.
- mesh part 15: triangles is 16, and 48 in the reference.

## Tyrant 2: PASS

- Warning: EM02B.EMD: mesh size 64836 bytes > reference 37172 (+74.4%)

### Reference comparison

- mesh: bytes is 64836, and 37172 in the reference.
- mesh part 0: vertices is 53, and 35 in the reference.
- mesh part 0: triangles is 32, and 20 in the reference.
- mesh part 0: quads is 0, and 19 in the reference.
- mesh part 1: vertices is 52, and 39 in the reference.
- mesh part 1: triangles is 22, and 52 in the reference.
- mesh part 1: quads is 0, and 11 in the reference.
- mesh part 2: vertices is 53, and 35 in the reference.
- mesh part 2: triangles is 32, and 36 in the reference.
- mesh part 2: quads is 0, and 15 in the reference.
- mesh part 3: vertices is 217, and 21 in the reference.
- mesh part 3: triangles is 384, and 8 in the reference.
- mesh part 3: quads is 0, and 13 in the reference.
- mesh part 4: vertices is 52, and 34 in the reference.
- mesh part 4: triangles is 32, and 22 in the reference.
- mesh part 4: quads is 0, and 21 in the reference.
- mesh part 5: vertices is 368, and 160 in the reference.
- mesh part 5: triangles is 404, and 202 in the reference.
- mesh part 5: quads is 0, and 53 in the reference.
- mesh part 6: vertices is 54, and 35 in the reference.
- mesh part 6: triangles is 34, and 32 in the reference.
- mesh part 6: quads is 0, and 17 in the reference.
- mesh part 7: vertices is 68, and 46 in the reference.
- mesh part 7: triangles is 40, and 44 in the reference.
- mesh part 7: quads is 0, and 22 in the reference.
- mesh part 8: vertices is 29, and 12 in the reference.
- mesh part 8: triangles is 30, and 8 in the reference.
- mesh part 8: quads is 0, and 6 in the reference.
- mesh part 9: vertices is 29, and 12 in the reference.
- mesh part 9: triangles is 30, and 8 in the reference.
- mesh part 9: quads is 0, and 6 in the reference.
- mesh part 10: vertices is 29, and 12 in the reference.
- mesh part 10: triangles is 30, and 8 in the reference.
- mesh part 10: quads is 0, and 6 in the reference.
- mesh part 11: vertices is 29, and 12 in the reference.
- mesh part 11: triangles is 30, and 8 in the reference.
- mesh part 11: quads is 0, and 6 in the reference.
- mesh part 12: vertices is 54, and 35 in the reference.
- mesh part 12: triangles is 34, and 32 in the reference.
- mesh part 12: quads is 0, and 17 in the reference.
- mesh part 13: vertices is 68, and 46 in the reference.
- mesh part 13: triangles is 40, and 44 in the reference.
- mesh part 13: quads is 0, and 22 in the reference.
- mesh part 14: vertices is 29, and 12 in the reference.
- mesh part 14: triangles is 30, and 8 in the reference.
- mesh part 14: quads is 0, and 6 in the reference.
- mesh part 15: vertices is 29, and 12 in the reference.
- mesh part 15: triangles is 30, and 8 in the reference.
- mesh part 15: quads is 0, and 6 in the reference.
- mesh part 16: vertices is 29, and 12 in the reference.
- mesh part 16: triangles is 30, and 8 in the reference.
- mesh part 16: quads is 0, and 6 in the reference.
- mesh part 17: vertices is 29, and 12 in the reference.
- mesh part 17: triangles is 30, and 8 in the reference.
- mesh part 17: quads is 0, and 6 in the reference.
- mesh part 18: vertices is 52, and 39 in the reference.
- mesh part 18: triangles is 22, and 52 in the reference.
- mesh part 18: quads is 0, and 11 in the reference.
- mesh part 19: vertices is 53, and 35 in the reference.
- mesh part 19: triangles is 32, and 36 in the reference.
- mesh part 19: quads is 0, and 15 in the reference.
- mesh part 20: vertices is 217, and 21 in the reference.
- mesh part 20: triangles is 384, and 8 in the reference.
- mesh part 20: quads is 0, and 13 in the reference.

## Tyrant 3: PASS

- Warning: EM02C.EMD: mesh size 93196 bytes > reference 7020 (+1227.6%)

### Reference comparison

- mesh: bytes is 93196, and 7020 in the reference.
- mesh part 0: vertices is 18, and 35 in the reference.
- mesh part 0: quads is 0, and 17 in the reference.
- mesh part 1: vertices is 634, and 46 in the reference.
- mesh part 1: triangles is 1232, and 44 in the reference.
- mesh part 1: quads is 0, and 22 in the reference.
- mesh part 2: vertices is 196, and 12 in the reference.
- mesh part 2: triangles is 384, and 8 in the reference.
- mesh part 2: quads is 0, and 6 in the reference.
- mesh part 3: vertices is 196, and 12 in the reference.
- mesh part 3: triangles is 384, and 8 in the reference.
- mesh part 3: quads is 0, and 6 in the reference.
- mesh part 4: vertices is 196, and 12 in the reference.
- mesh part 4: triangles is 384, and 8 in the reference.
- mesh part 4: quads is 0, and 6 in the reference.
- mesh part 5: vertices is 196, and 12 in the reference.
- mesh part 5: triangles is 384, and 8 in the reference.
- mesh part 5: quads is 0, and 6 in the reference.

## Alligator: PASS

No errors or warnings from the structure and TIM checks.

### Reference comparison

- mesh: bytes is 39612, and 91620 in the reference.
- mesh part 0: vertices is 26, and 134 in the reference.
- mesh part 0: triangles is 48, and 252 in the reference.
- mesh part 1: vertices is 37, and 134 in the reference.
- mesh part 1: triangles is 64, and 252 in the reference.
- mesh part 2: vertices is 13, and 33 in the reference.
- mesh part 2: quads is 0, and 20 in the reference.
- mesh part 3: vertices is 13, and 26 in the reference.
- mesh part 3: triangles is 22, and 16 in the reference.
- mesh part 3: quads is 0, and 16 in the reference.
- mesh part 4: vertices is 13, and 26 in the reference.
- mesh part 4: triangles is 22, and 18 in the reference.
- mesh part 4: quads is 0, and 13 in the reference.
- mesh part 5: vertices is 37, and 134 in the reference.
- mesh part 5: triangles is 64, and 252 in the reference.
- mesh part 6: vertices is 13, and 6 in the reference.
- mesh part 6: triangles is 22, and 2 in the reference.
- mesh part 7: vertices is 190, and 134 in the reference.
- mesh part 7: triangles is 372, and 252 in the reference.
- mesh part 8: vertices is 13, and 33 in the reference.
- mesh part 8: quads is 0, and 20 in the reference.
- mesh part 9: vertices is 13, and 26 in the reference.
- mesh part 9: triangles is 22, and 16 in the reference.
- mesh part 9: quads is 0, and 16 in the reference.
- mesh part 10: vertices is 13, and 26 in the reference.
- mesh part 10: triangles is 22, and 18 in the reference.
- mesh part 10: quads is 0, and 13 in the reference.
- mesh part 11: vertices is 34, and 134 in the reference.
- mesh part 11: triangles is 64, and 252 in the reference.
- mesh part 12: vertices is 42, and 134 in the reference.
- mesh part 12: triangles is 80, and 252 in the reference.
- mesh part 13: vertices is 26, and 134 in the reference.
- mesh part 13: triangles is 48, and 252 in the reference.
- mesh part 14: vertices is 10, and 134 in the reference.
- mesh part 14: triangles is 16, and 252 in the reference.
- mesh part 15: vertices is 35, and 134 in the reference.
- mesh part 15: triangles is 64, and 252 in the reference.
- mesh part 16: vertices is 13, and 10 in the reference.
- mesh part 16: triangles is 22, and 8 in the reference.
- mesh part 16: quads is 0, and 4 in the reference.
- mesh part 17: vertices is 13, and 9 in the reference.
- mesh part 17: triangles is 22, and 4 in the reference.
- mesh part 17: quads is 0, and 5 in the reference.
- mesh part 18: vertices is 13, and 14 in the reference.
- mesh part 18: triangles is 22, and 6 in the reference.
- mesh part 18: quads is 0, and 9 in the reference.
- mesh part 19: vertices is 13, and 10 in the reference.
- mesh part 19: triangles is 22, and 8 in the reference.
- mesh part 19: quads is 0, and 4 in the reference.
- mesh part 20: vertices is 13, and 9 in the reference.
- mesh part 20: triangles is 22, and 4 in the reference.
- mesh part 20: quads is 0, and 5 in the reference.
- mesh part 21: vertices is 13, and 14 in the reference.
- mesh part 21: triangles is 22, and 6 in the reference.
- mesh part 21: quads is 0, and 9 in the reference.
- mesh part 22: vertices is 13, and 4 in the reference.
- mesh part 22: triangles is 22, and 0 in the reference.
- mesh part 22: quads is 0, and 1 in the reference.

## Ivy: PASS

- Warning: EM02E.EMD: mesh size 70852 bytes > reference 31084 (+127.9%)
- Warning: EM039.EMD: mesh size 70852 bytes > reference 31084 (+127.9%)

### Reference comparison

- mesh: bytes is 70852, and 31084 in the reference.
- mesh part 0: vertices is 13, and 27 in the reference.
- mesh part 0: quads is 0, and 14 in the reference.
- mesh part 1: vertices is 13, and 22 in the reference.
- mesh part 1: triangles is 22, and 8 in the reference.
- mesh part 1: quads is 0, and 16 in the reference.
- mesh part 2: vertices is 13, and 19 in the reference.
- mesh part 2: triangles is 22, and 8 in the reference.
- mesh part 2: quads is 0, and 12 in the reference.
- mesh part 3: vertices is 13, and 12 in the reference.
- mesh part 3: triangles is 22, and 14 in the reference.
- mesh part 3: quads is 0, and 3 in the reference.
- mesh part 4: triangles is 22, and 4 in the reference.
- mesh part 4: quads is 0, and 8 in the reference.
- mesh part 5: vertices is 13, and 22 in the reference.
- mesh part 5: triangles is 22, and 8 in the reference.
- mesh part 5: quads is 0, and 16 in the reference.
- mesh part 6: vertices is 13, and 19 in the reference.
- mesh part 6: triangles is 22, and 8 in the reference.
- mesh part 6: quads is 0, and 12 in the reference.
- mesh part 7: vertices is 13, and 12 in the reference.
- mesh part 7: triangles is 22, and 14 in the reference.
- mesh part 7: quads is 0, and 3 in the reference.
- mesh part 8: triangles is 22, and 4 in the reference.
- mesh part 8: quads is 0, and 8 in the reference.
- mesh part 9: vertices is 13, and 16 in the reference.
- mesh part 9: triangles is 22, and 20 in the reference.
- mesh part 9: quads is 0, and 4 in the reference.
- mesh part 10: vertices is 18, and 73 in the reference.
- mesh part 10: triangles is 32, and 72 in the reference.
- mesh part 10: quads is 0, and 29 in the reference.
- mesh part 11: vertices is 190, and 65 in the reference.
- mesh part 11: triangles is 372, and 44 in the reference.
- mesh part 11: quads is 0, and 38 in the reference.
- mesh part 12: vertices is 13, and 57 in the reference.
- mesh part 12: triangles is 22, and 44 in the reference.
- mesh part 12: quads is 0, and 31 in the reference.
- mesh part 13: vertices is 13, and 57 in the reference.
- mesh part 13: triangles is 22, and 44 in the reference.
- mesh part 13: quads is 0, and 31 in the reference.
- mesh part 14: vertices is 34, and 25 in the reference.
- mesh part 14: triangles is 64, and 20 in the reference.
- mesh part 14: quads is 0, and 13 in the reference.
- mesh part 15: vertices is 35, and 17 in the reference.
- mesh part 15: triangles is 64, and 4 in the reference.
- mesh part 15: quads is 0, and 13 in the reference.
- mesh part 16: vertices is 35, and 13 in the reference.
- mesh part 16: triangles is 64, and 4 in the reference.
- mesh part 16: quads is 0, and 9 in the reference.
- mesh part 17: vertices is 196, and 14 in the reference.
- mesh part 17: triangles is 384, and 8 in the reference.
- mesh part 17: quads is 0, and 8 in the reference.
- mesh part 18: vertices is 35, and 9 in the reference.
- mesh part 18: triangles is 64, and 4 in the reference.
- mesh part 18: quads is 0, and 4 in the reference.
- mesh part 19: vertices is 37, and 9 in the reference.
- mesh part 19: triangles is 64, and 4 in the reference.
- mesh part 19: quads is 0, and 4 in the reference.
- mesh part 20: vertices is 34, and 25 in the reference.
- mesh part 20: triangles is 64, and 20 in the reference.
- mesh part 20: quads is 0, and 13 in the reference.
- mesh part 21: vertices is 35, and 17 in the reference.
- mesh part 21: triangles is 64, and 4 in the reference.
- mesh part 21: quads is 0, and 13 in the reference.
- mesh part 22: vertices is 35, and 13 in the reference.
- mesh part 22: triangles is 64, and 4 in the reference.
- mesh part 22: quads is 0, and 9 in the reference.
- mesh part 23: vertices is 196, and 14 in the reference.
- mesh part 23: triangles is 384, and 8 in the reference.
- mesh part 23: quads is 0, and 8 in the reference.
- mesh part 24: vertices is 37, and 9 in the reference.
- mesh part 24: triangles is 64, and 4 in the reference.
- mesh part 24: quads is 0, and 4 in the reference.
- mesh part 25: vertices is 35, and 9 in the reference.
- mesh part 25: triangles is 64, and 4 in the reference.
- mesh part 25: quads is 0, and 4 in the reference.
- mesh: bytes is 70852, and 31084 in the reference.
- mesh part 0: vertices is 13, and 27 in the reference.
- mesh part 0: quads is 0, and 14 in the reference.
- mesh part 1: vertices is 13, and 22 in the reference.
- mesh part 1: triangles is 22, and 8 in the reference.
- mesh part 1: quads is 0, and 16 in the reference.
- mesh part 2: vertices is 13, and 19 in the reference.
- mesh part 2: triangles is 22, and 8 in the reference.
- mesh part 2: quads is 0, and 12 in the reference.
- mesh part 3: vertices is 13, and 12 in the reference.
- mesh part 3: triangles is 22, and 14 in the reference.
- mesh part 3: quads is 0, and 3 in the reference.
- mesh part 4: triangles is 22, and 4 in the reference.
- mesh part 4: quads is 0, and 8 in the reference.
- mesh part 5: vertices is 13, and 22 in the reference.
- mesh part 5: triangles is 22, and 8 in the reference.
- mesh part 5: quads is 0, and 16 in the reference.
- mesh part 6: vertices is 13, and 19 in the reference.
- mesh part 6: triangles is 22, and 8 in the reference.
- mesh part 6: quads is 0, and 12 in the reference.
- mesh part 7: vertices is 13, and 12 in the reference.
- mesh part 7: triangles is 22, and 14 in the reference.
- mesh part 7: quads is 0, and 3 in the reference.
- mesh part 8: triangles is 22, and 4 in the reference.
- mesh part 8: quads is 0, and 8 in the reference.
- mesh part 9: vertices is 13, and 16 in the reference.
- mesh part 9: triangles is 22, and 20 in the reference.
- mesh part 9: quads is 0, and 4 in the reference.
- mesh part 10: vertices is 18, and 73 in the reference.
- mesh part 10: triangles is 32, and 72 in the reference.
- mesh part 10: quads is 0, and 29 in the reference.
- mesh part 11: vertices is 190, and 65 in the reference.
- mesh part 11: triangles is 372, and 44 in the reference.
- mesh part 11: quads is 0, and 38 in the reference.
- mesh part 12: vertices is 13, and 57 in the reference.
- mesh part 12: triangles is 22, and 44 in the reference.
- mesh part 12: quads is 0, and 31 in the reference.
- mesh part 13: vertices is 13, and 57 in the reference.
- mesh part 13: triangles is 22, and 44 in the reference.
- mesh part 13: quads is 0, and 31 in the reference.
- mesh part 14: vertices is 34, and 25 in the reference.
- mesh part 14: triangles is 64, and 20 in the reference.
- mesh part 14: quads is 0, and 13 in the reference.
- mesh part 15: vertices is 35, and 17 in the reference.
- mesh part 15: triangles is 64, and 4 in the reference.
- mesh part 15: quads is 0, and 13 in the reference.
- mesh part 16: vertices is 35, and 13 in the reference.
- mesh part 16: triangles is 64, and 4 in the reference.
- mesh part 16: quads is 0, and 9 in the reference.
- mesh part 17: vertices is 196, and 14 in the reference.
- mesh part 17: triangles is 384, and 8 in the reference.
- mesh part 17: quads is 0, and 8 in the reference.
- mesh part 18: vertices is 35, and 9 in the reference.
- mesh part 18: triangles is 64, and 4 in the reference.
- mesh part 18: quads is 0, and 4 in the reference.
- mesh part 19: vertices is 37, and 9 in the reference.
- mesh part 19: triangles is 64, and 4 in the reference.
- mesh part 19: quads is 0, and 4 in the reference.
- mesh part 20: vertices is 34, and 25 in the reference.
- mesh part 20: triangles is 64, and 20 in the reference.
- mesh part 20: quads is 0, and 13 in the reference.
- mesh part 21: vertices is 35, and 17 in the reference.
- mesh part 21: triangles is 64, and 4 in the reference.
- mesh part 21: quads is 0, and 13 in the reference.
- mesh part 22: vertices is 35, and 13 in the reference.
- mesh part 22: triangles is 64, and 4 in the reference.
- mesh part 22: quads is 0, and 9 in the reference.
- mesh part 23: vertices is 196, and 14 in the reference.
- mesh part 23: triangles is 384, and 8 in the reference.
- mesh part 23: quads is 0, and 8 in the reference.
- mesh part 24: vertices is 37, and 9 in the reference.
- mesh part 24: triangles is 64, and 4 in the reference.
- mesh part 24: quads is 0, and 4 in the reference.
- mesh part 25: vertices is 35, and 9 in the reference.
- mesh part 25: triangles is 64, and 4 in the reference.
- mesh part 25: quads is 0, and 4 in the reference.
