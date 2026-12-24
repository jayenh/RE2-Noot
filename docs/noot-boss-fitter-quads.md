# Quads in the boss fitter

The [boss fitter](noot/boss-fitter.md) merges pairs of triangles into quads. A quad and its texture
coordinates take 32 bytes of an EMD, and two triangles take 48. `tools/NootFit/QuadMerger.cs`
does this to each finished mesh part, so the shape, the vertices and the normals are the same as
without it. Regular enemies are not changed.

This is on by default. To get the old output of only triangles, add `--quads off`:

```
dotnet run --project tools/NootFit -- --pingu <EM020.EMD> --pingu-tim <EM020.TIM> --target <EM0xx.EMD> --out <directory> --id <hex> --quads off
```

## Which pairs are merged

Two triangles that share an edge become a quad if:

- they are flat, to within `QuadMerger.MaxFold` (5 degrees);
- the quad is convex, with a real turn at every corner;
- they use the same texture page and palette;
- the texture coordinates and normals are the same on both sides of the edge, as a quad only has
  room for one of each at a corner.

Each triangle is merged with the first neighbour that fits. The rest stay triangles.

## Corner order

The corners go in a Z, not around the outside: a quad is read as the triangles 0, 1, 2 and
1, 3, 2 (`Shape.FromPart`). The shared edge is always from corner 1 to corner 2, so a quad is
split back into the two triangles it was made from.

## Result

Vertices and parts are the same in every boss.

| Skin | EMD bytes, triangles only | With quads | Christmas |
|---|---|---|---|
| Birkin 1 | 177924 | 174308 | 159772 |
| Birkin 2 | 211972 | 208628 | 193124 |
| Birkin 4 | 236968 | 232424 | 204968 |
| Birkin 5 | 293324 | 288396 | 273812 |

Quads alone do not reach the reference size. Allowing a fold of 20 degrees would only save another
1120 bytes on Birkin 1, so the limit is kept small.

The committed skins were made before this and only have triangles. Nothing has been tried in the game.
