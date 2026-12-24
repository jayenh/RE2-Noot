# Pingu boss fitter

How `tools/NootFit` fits Pingu to the Tyrants, G and Birkin. Everything in
[Pingu fitter](fitter.md) about running it, its limits and its texture also applies here. Only
the shape is made differently. Regular enemies do not use any of this.

Birkin forms are no longer fitted: they use the unchanged Christmas meshes ([fallback](birkin-christmas-mesh.md)).

![Every boss from the front and the side, posed](../images/noot-bosses/boss-fitter.png)

The committed skins are these fits, made with `tools/noot/build-bosses.sh`.
They were made before the fitter could merge triangles into [quads](../noot-boss-fitter-quads.md), so
use `--quads off` to get the same files. Birkin 1 and G5 also differ in their
[spare parts](#spare-parts), which were made smaller later.

## Method

1. **Plan.** `BossPlan.cs` lists, for each boss ID, which bones carry the body, head, arms, feet,
   claws and tail. A target with a different number of bones is refused.
2. **One body.** All of Pingu's body goes on one bone, so it cannot come apart when the boss
   moves. The skull is sunk a fifth of its height into the body, and a black piece fills the neck
   behind it. Bosses with no separate head bone have the head on the body too.
3. **Scale.** Pingu is scaled evenly to the boss's height, then stretched in width and depth by
   the limits below. Tails do not count towards the height. G Adult and Birkin 5 always have
   their legs bent, so their height and floor come from the median height of the root bone in
   their animations, not from the unposed skeleton.
4. **Arms** are Pingu's wings, moved out to the sides of the body and down to its shoulders. The
   slices on each bone overlap, so elbows have no gaps.
5. **Feet** are Pingu's, at the bottom of each leg and as far apart as his own. An upright
   Pingu's thighs are inside his body, so only a short black shin shows.
6. **Extra parts** are pieces of Pingu, not tubes:

| Part | Made from |
|---|---|
| Claws | Black wing tips, at least a third as thick as they are long |
| Tyrant 3's claws, which are at its floor | Orange feet |
| Tails, and the legs of G Adult and Birkin 5 | Black bodies that overlap |
| G5 tentacle | A whole Pingu at the tip, with a row of overlapping black bodies behind him |
| Eyes | Nothing: they are not separate parts, so the new mesh replaces them |

Skeletons, animations and morph data are copied unchanged.

## Stretch limits

| Constant | Value | Reason |
|---|---|---|
| `BossFit.MaxWidthStretch` | 1.6 | G5's morphing part needs 1.58 to be covered. At 1.6 the body is still slightly taller than it is deep, and any more would make it a slab |
| `BossFit.MaxHeadStretch` | 1.3 | As for regular enemies. The head looks flattened beyond this |

Most bosses need no stretch, as Pingu is wider than they are for his height. The three long ones
(G Embryo, G Adult and the G5 tentacle) reach the limit in depth.

## Texture

The TIM has the target's full size and palettes. Every page is a copy of Pingu's own and every
palette is his, as described in [Pingu's texture](tim-uv.md), so none of the boss's pixels are
left. All parts, spares included, sample only his black, white, orange and eyes. White is only
used for the belly patch and the eyes.

## Spare parts

A spare as big as the body is a whole Pingu of the spare's own size. Only G5 has one. Other spares
are a black octahedron of the spare's own size: 6 vertices and 8 triangles. Specks stay specks.
Vertices reserved for morph data are unused, and are at the centre of the spare.

Birkin 1 is the only Birkin with spares (parts 16 to 18). They used to be a wing or a body of about
30 triangles each. The parts of 212 vertices and 384 triangles in every Birkin are not spares: they
are its two feet, which are Pingu's own.

**G5 (0x36)** swaps in a spare for its body while it morphs. The morph data moves the first 635
vertices of that part, so they are kept unused, leaving 237 for Pingu. His feet and the back of
his head are simplified to fit, but not his eyes, body or wings. The part used to be sized from
the normal body rather than the old spare, and its face was distorted.

## Limits of the result

- Nothing has been tried in the game.
- G5's Pingu does not change shape between morph stages, as that would need new morph data. In
  the flattest stage he is taller than the old model was.
- The G Embryo's body is upright in its idle and crawl. It still turns over in its roll and leap,
  as those animations are unchanged. The render check used to show it part way through the roll,
  which is why it looked tumbled; it now avoids upside-down frames (see
  [render check](render-check.md)).
- G Adult's huge arm and tail, and Birkin 5's six limbs, still reach well past Pingu's body.

## Validator findings

The game's graphics freeze when a Birkin is in a scene. The
[boss validator](boss-emd-validator.md) was run on every boss skin to find a fitter bug behind it,
Birkin forms first. **It found no errors or warnings, so there was no bug to fix.** The fitter,
the validator's checks and the skins are unchanged. See the
[report](boss-emd-validation-report.md).

This rules out the structural EMD and TIM problems that the validator checks for: bad polygon
indices, morphs of missing vertices, misaligned or overlapping sections, bone and animation
mismatches, and inconsistent TIMs. Two things outside the validator were also checked by hand:

- Building every boss again gives the committed files byte for byte, so no skin is out of date.
- Each polygon list's texture coordinates are inside the mesh section, and no polygon uses the
  same vertex twice.

What is left is limits in the game that the files do not show. The validator does not check
these, and nothing here shows that they cause the freeze:

| Skin | EMD bytes (Christmas) | Vertices (Christmas) | Polygons (Christmas) |
|---|---|---|---|
| Birkin 1 | 177924 (159772) | 1717 (833) | 1674 (1183) |
| Birkin 2 | 211972 (193124) | 1553 (684) | 1650 (965) |
| Birkin 4 | 236968 (204968) | 1866 (788) | 2024 (1065) |
| Birkin 5 | 293324 (273812) | 2075 (1031) | 1964 (1427) |

`NootBossReportTests` runs the validator on every boss skin and fails on any error.
