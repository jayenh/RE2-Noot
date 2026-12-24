# Likeness gate

`NootLikenessGateTests` in `biorand-cli.Tests/NootLikenessGateTests.cs` runs the
[render check](render-check.md) on every `[NOOT]` skin, so a change that makes a skin look
less like the Pingu dog (`[XMAS] Pingu/EM020.EMD`) fails the test suite.

## What it checks

- It reads `Noot Files/DATAPACKS/NootEdition/data/re2/emd` from the repository. No game
  install and no build output are needed.
- Every folder there whose name starts with `[NOOT]` is searched for `EM0xx.EMD` files. Each
  one is rendered in its posed frame with its `EM0xx.TIM` and scored with
  `RenderCommand.Render(...).Score.Failures()`, the same API and thresholds as the command.
  The thresholds are not changed.
- IDs listed in [known gaps](known-gaps.md) (0x26, 0x29, 0x32, 0x3B) are skipped, as they have
  no `[NOOT]` model.
- A model with no TIM, or one that cannot be rendered, is a failure. The others are still
  checked.
- All failures are reported together in one assertion message, one line per model, for
  example `[NOOT] Pingu Tyrant 1 EM02A (0x2A): black is below 54.2%`.

## Tests

| Test | What it shows |
|---|---|
| `Every_noot_skin_passes_the_posed_likeness_check` | Every `[NOOT]` model in the repository passes |
| `White_tim_fails_and_every_failing_skin_is_reported` | A copy of two skins with all-white palettes fails, and both are reported |
| `Known_gap_ids_are_skipped` | A `EM026.EMD` in a `[NOOT]` folder is not read, because 0x26 is a known gap |

The second test works on a temporary copy, so the repository's skins are not changed.

## Adding a skin

Put the new `[NOOT]` folder under the datapack path above, with its `EM0xx.EMD` and
`EM0xx.TIM`. The gate picks it up with no other change. If it fails, the message gives the
score and the reasons. Fix the skin (see [fitter](fitter.md) and the likeness notes for each
group), not the thresholds.
