# Tyrant skin regeneration

The three [NOOT] Tyrant skins, rebuilt for GitHub issue #62 with the boss fitter fixes from #58
([boss fitter](boss-fitter.md)). Only the EMD files changed: the rebuilt TIMs are identical to
the old ones, and there are no new sounds.

## Rebuilding

`tools/noot/build-bosses.sh` rebuilds every boss. For the Tyrants only, run it and then restore
the G and Birkin folders:

```
tools/noot/build-bosses.sh
git checkout -- "Noot Files/DATAPACKS/NootEdition/data/re2/emd/[[]NOOT] Pingu "{Birkin,G}*
```

## Results

The posed likeness check ([render check](render-check.md)) needs at least 54.2% black, no more
than 22.0% white and at least 3% orange. The [UV coverage check](uv-coverage.md) needs no
polygon or pixel outside Pingu's. All three pass both, so none is added to the known gaps.

| ID | Skin | Black / white / orange | Likeness | Polygons outside | Other pixel areas | Coverage |
|---|---|---|---|---|---|---|
| 0x2A | Tyrant 1 | 71.6 / 11.6 / 16.6 | pass | 0 of 1580 | 0 | pass |
| 0x2B | Tyrant 2 | 71.5 / 11.4 / 16.9 | pass | 0 of 1732 | 0 | pass |
| 0x2C | Tyrant 3 | 71.7 / 13.8 / 14.3 | pass | 0 of 2800 | 0 | pass |

For comparison, the Pingu dog (EM020) is 69.2 / 12.0 / 18.5.

## Renders

A walk frame, as picked by the render check.

| Skin | Side | Front |
|---|---|---|
| Tyrant 1 | ![Tyrant 1 side](renders/bosses/tyrant1-side.png) | ![Tyrant 1 front](renders/bosses/tyrant1-front.png) |
| Tyrant 2 | ![Tyrant 2 side](renders/bosses/tyrant2-side.png) | ![Tyrant 2 front](renders/bosses/tyrant2-front.png) |
| Tyrant 3 | ![Tyrant 3 side](renders/bosses/tyrant3-side.png) | ![Tyrant 3 front](renders/bosses/tyrant3-front.png) |

## Still different from the dog

Both checks pass, but by eye:

- The belly patch is hard to see from the side.
- Tyrant 2's claws show as thin black spikes in front of the body.

The skins have not been tried in the game. The Tyrant figures in
[boss likeness](likeness-bosses.md) and [UV coverage](uv-coverage.md) are from the earlier
files.
