# Boss EMD and TIM validator

Checks every boss `[NOOT]` skin, and the Alligator and Ivy skins, without running the game, to help find the cause of the Birkin
graphics freeze. From anywhere in the repository:

```
dotnet run --project tools/NootRender -c Release -- --validate-bosses [--out <file>]
```

The report goes to the console, and with `--out` also to a Markdown file. The committed
[report](boss-emd-validation-report.md) was made with:

```
dotnet run --project tools/NootRender -c Release -- --validate-bosses --out docs/noot/boss-emd-validation-report.md
```

The exit code is 1 if any skin has an error, or if the tool could not run, and otherwise 0.

## Which skins

Every Birkin, G and Tyrant folder in the Noot `emd` folder, and any that
`tools/noot/build-bosses.sh` builds but is missing. Birkin forms come first, then G, then
Tyrants, then Alligator and Ivy; in each group failures come first. Alligator and Ivy are
compared with the Christmas EMDs that `tools/noot/build-creatures.sh` fits them to. An EMD that
neither script names is listed as `no reference`, which is not a failure. Birkin 3 has no skin (see
[known gaps](known-gaps.md)), so it is listed as `NO SKIN`, which is not a failure.

## Checks

| Check | What it does | Details |
|---|---|---|
| Files | Each EMD that the build script names is there, and each EMD has a TIM | Missing files are errors |
| EMD structure | Offsets, mesh lists, polygon indices, morph references and bone counts | [EMD structure check](emd-structure.md) |
| TIM | Block lengths, colours and palettes agree; size, depth and palette count are compared with the Christmas TIM | [TIM check](tim-check.md) |
| Reference comparison | Sizes and counts against the Christmas EMD that the skin was fitted to | [EMD comparison](emd-compare.md) |

A mesh section bigger than the reference's is a warning, such as
`mesh size 64028 bytes > reference 45876 (+39.6%)`. The report's summary table gives each
EMD's mesh bytes: ours, the reference's and the difference.

A skin fails if it has an error. Warnings, such as a TIM that differs from the Christmas one,
do not fail it.

In the comparison, `UNEXPECTED` marks a difference other than the mesh's size, vertices or
polygons. It is highlighted but does not fail the skin. `ERROR` marks a morph that does not fit,
or a section that cannot be read, and does fail it.

A pass does not show that the game will load the skin: the game's limit on the size of a
model in memory is not known, so only the comparison with the reference is made.
