# Boss UV coverage test

`Every_boss_noot_skin_passes_uv_coverage` in `biorand-cli.Tests/NootUvCoverageTests.cs` runs the
[UV coverage check](uv-coverage.md) on every boss `[NOOT]` skin, so a change that lets a boss
skin show texture other than Pingu's fails the test suite. It extends the repo-wide
[likeness gate](likeness-gate.md), which runs the render check on every `[NOOT]` skin.

## What it covers

- The boss folders are the ones `UvCoverage.BossFolders` finds in
  `Noot Files/DATAPACKS/NootEdition/data/re2/emd`: `[NOOT] Pingu Tyrant 1` to `3`, `G Embryo`,
  `G Adult`, `G5`, `G5 Tentacle`, and `Birkin 1`, `2`, `4`, `5`. The same list is used by
  `--coverage-bosses`.
- Every `EM0xx.EMD` in those folders is read with its `EM0xx.TIM` and checked against the Pingu
  dog's TIM, `Christmas Files/.../[XMAS] Pingu/EM020.TIM`. The check is not changed.
- IDs listed in [known gaps](known-gaps.md) are skipped, using the same list and the same
  `NootLikenessGateTests.KnownGaps()` as the likeness gate.
- A model that cannot be read fails, but the others are still checked.
- It does not cover zombie or other non-boss skins.

## When it fails

All failures are reported together, one line per model. Each line gives the skin and model, the
number of polygons outside the Pingu region out of the total, then each part that has some:

```
[NOOT] Pingu Tyrant 1 EM02A (0x2A): 1 of 2 polygons outside; part 0: 1 polygons (quads 0)
```

A part beyond the last bone is marked `(swap-in)`. Other pixels are listed by TIM page and
palette, with the number of pixels that are not Pingu's.

## Running it

```
dotnet test biorand-cli.Tests/biorand-cli.Tests.csproj -c Release --filter "FullyQualifiedName~NootUvCoverageTests"
```

It reads the repository only, so no game install or build output is needed.
