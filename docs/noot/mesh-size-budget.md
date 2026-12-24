# Mesh size budget

The fitter can hold a skin's mesh to a size budget, so that it is no bigger than the model it
replaces. The build scripts turn this on for every Birkin form, the Alligator and Ivy.

## The option

```
NootFit ... --budget on|off|<bytes>
```

| Value | Budget |
|---|---|
| `off` (default) | None. The fit is as without the option |
| `on` | The mesh section's bytes in the `--target` EMD: the validator's mesh size of the reference |
| `<bytes>` | That many bytes of mesh section |

## What it does

1. An enemy that is not a boss (Alligator, Ivy) gets what a boss always has: flat pairs of
   triangles become [quads](../noot-boss-fitter-quads.md) (unless `--quads off`), and a spare part
   smaller than the body is a small octahedron of its size.
2. If the mesh is still too big, detail is reduced a step at a time until it fits:
   1. The filler (mostly hidden black pieces) becomes ellipsoids of 8 x 5, then 6 x 4, then
      4 x 3 segments.
   2. The feet have nearby vertices merged, further at each step.
   3. So do the head, body and wings, and the feet with them. The eyes are kept.
3. The first fit within the budget must pass the [UV coverage](uv-coverage.md) and
   [likeness](likeness-gate.md) checks.
4. If it fails them, or nothing fits, the fitter stops with an error that names the skin, its
   size and the budget, and writes no files.

Part counts and the number of vertices that morph data moves do not change.

To run the checks itself, `NootFit` compiles their sources from `tools/NootRender`.

## Limits

- The committed Birkin skins have been regenerated within budget, and a test keeps them there. The
  Alligator and Ivy skins have not been regenerated.
- Merged pieces look more angular, and the likeness check only counts colours. Look at the
  renders after regenerating. Nothing has been tried in the game.
