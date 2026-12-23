# Pingu fitter

`tools/NootFit` makes a Pingu version of an RE2 creature. It keeps the creature's skeleton
and animations and replaces only its mesh and texture.

```
dotnet run --project tools/NootFit -- --pingu <EM020.EMD> --pingu-tim <EM020.TIM> --target <EM0xx.EMD> --out <directory> --id <hex>
```

The Pingu files are in `Christmas Files/DATAPACKS/XmasEdition/data/re2/emd/[XMAS] Pingu`.
Run it from inside the repository, as it reads `docs/noot/enemy-inventory.json`. It writes
`EM0xx.EMD` and `EM0xx.TIM`, named after `--id`, or prints an error and writes neither.

## Method

1. **Cut up Pingu.** The source has three real parts: the head, the body with its wings, and
   the feet. They are split into head, torso, two wings and two feet.
2. **Work out the target's body plan.** Each bone is sorted by the size and place of its old
   mesh, with the figure unposed:
   - the trunk is the large central part nearest the root;
   - the head is the high, forward central part that has no limbs;
   - off-centre runs of bones are legs if they reach the ground, otherwise arms.
3. **Dress each bone.** Pieces are placed over the old mesh and stored relative to the joint:
   - the torso and wings are stretched over all the bones they cover, then sliced per bone,
     with the cuts closed;
   - the head is scaled evenly, so it stays round until step 4;
   - feet go on the lowest bone of each leg;
   - other limb and tail bones get a plain body-coloured shape;
   - bones that were as good as empty, and anything attached to the head (such as a jaw or
     tongue), get the 7-unit speck the Pingu dog uses for its own unused bones.
4. **Match the size.** Every segment is stretched about its joint, separately on X, Y and Z,
   until the figure is within 1% of the inventory's size for that ID. If the ID has no
   inventory model, the target is measured instead.
5. **Fill the spare parts.** Some creatures have mesh parts beyond their last bone, which the
   game swaps in (a zombie has two). Each copies the bone it most resembles, so the number of
   parts does not change.

Every section other than the mesh is copied unchanged. For creatures with a morph section
(lickers, G and Birkin, among others), that includes new positions for the first vertices of
some parts. The fitter puts that many unused vertices at the start of each part, so morphing
should not pull the Pingu mesh apart.

The output always has a mesh. This matters because BioRand treats a zero-length EMD as
"make a zombie from a player model".

## Limits

| Limit | Value | Reason |
|---|---|---|
| Vertices in a part | 872 | Most used by any Christmas skin |
| Vertices in total | 6006 | Most used by any Christmas skin |
| Polygons in total | 4893 | Most used by any Christmas skin |
| Vertex, normal or polygon data | 65535 bytes each | `Md1.Builder` stores 16-bit offsets |
| Texture | The target's width, height and palettes | Read from the TIM beside the target, or else the inventory |

The game's real mesh limits are not documented, so the first three are only known to be safe.
The Pingu mesh uses just the left half and first palette of its TIM. Those are repeated to
fill the target's size and palettes: see [Pingu's texture](tim-uv.md), which also covers the
`--audit` command that reports the colours each part samples.

## Known gaps

- Output has been checked by reading it back and by rendering it unposed, not in the game.
- Zombies, lickers and Tyrant 1 come out best. The dog has a gap at the neck. Creatures of other shapes convert,
  but may need work: the spider and ivy, for example, are not good likenesses.
- These Christmas models are refused:
  - `Mutant Santa 5/em036` (0x36) needs 906 vertices in one part, because of its morph data.
  - `Tinsel/EM023` and `Zombies.Special/EM011` have a different shape from the model the
    inventory measured for their ID, and cannot be stretched to its size.
