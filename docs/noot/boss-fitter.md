# Pingu boss fitter

How `tools/NootFit` fits Pingu to the Tyrants, G and Birkin. Everything in
[Pingu fitter](fitter.md) about running it, its limits and its texture also applies here. Only
the shape is made differently. Regular enemies do not use any of this.

![Every boss from the front and the side, posed](../images/noot-bosses/boss-fitter.png)

These are new fits, not the committed skins, which need regenerating with
`tools/noot/build-bosses.sh` to match.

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

A spare as big as the body is a whole Pingu of the spare's own size. Other spares are a black
wing if long, or a black body if not. Specks stay specks.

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
