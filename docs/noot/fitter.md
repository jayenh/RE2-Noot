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
   the feet. They are split into head, torso, two wings and two feet. The torso is recoloured
   black on the back, sides and ends, leaving a small white belly patch on the front (about an
   eighth of its surface, where the dog has over a third).
2. **Work out the target's body plan.** Each bone is sorted by the size and place of its old
   mesh, with the figure unposed:
   - the trunk is the large central part nearest the root;
   - the head is the high, forward central part that has no limbs;
   - off-centre runs of bones are legs if they reach the ground, otherwise arms. The lowest
     bone of each leg is its foot.
3. **Choose one scale.** The uniform scale makes Pingu, as he stands on his own, as tall as the
   target's unposed figure. Depth (X) and width (Z) may be stretched further to suit a wider
   target, by at most `Fitter.MaxWidthStretch` (1.3) times that scale, and are never scaled
   by less. A crawling target gets a Pingu lying on his front, sized by the same rule.
4. **Dress each bone.** Pieces are placed around the target's joints and stored relative to them:
   - the torso has Pingu's own size at the scale above, centred on the trunk bones and sliced
     between them, with the cuts closed in black. The end bones take whatever reaches past
     the trunk;
   - the head has the same scale, at Pingu's own height above the floor;
   - arms get Pingu's black wings, which are as long as the arms they cover, so they follow the
     animations, and otherwise keep the scale above;
   - feet are Pingu's, large, round and orange. They have the same scale as the torso, so they
     keep his foot-to-body ratio, and stand where the lowest bone of each leg did. If that bone
     was much taller than the foot (a spider's whole leg), a black leg shows above it;
   - other leg, tail and extra bones get a plain black shape the size of the old mesh;
   - bones that were as good as empty, and anything attached to the head (such as a jaw or
     tongue), get the 7-unit speck the Pingu dog uses for its own unused bones.

   Anything reaching above the figure's height or below its floor is flattened to it, and the
   lowest point is put on the target's floor. The height and width come from the inventory's size
   for the ID, or from the target if the ID has no inventory model. The floor always comes from
   the target.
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
- Pingu keeps his shape rather than the target's, so thin arms and legs can be hidden inside
  his body, and a long or wide creature can reach well past it.
- Zombies, lickers and Tyrant 1 come out best. The dog has a gap at the neck. Creatures of other shapes convert,
  but may need work: the spider and ivy, for example, are not good likenesses.
- `Mutant Santa 5/em036` (0x36) is refused: it needs more than 872 vertices in one part,
  because of its morph data. `tools/NootBoss` fits it with less detail.
