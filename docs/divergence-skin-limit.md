# Divergence from upstream: enemy skin limit

Upstream BioRand stores at most 35 enemy skins in a config string (`RandoConfig.MaxEnemySkins`).
This fork raises the limit to 64, to make room for the Christmas and `[NOOT]` skins.

## Format

A config string is a bitfield written as base-32 digits (5 bits each). The enemy skins are its
last field: 35 bits, exactly 7 digits.

- Skins 0-34 are stored where they always were.
- Skins 35-63 are stored in an extra block of 6 digits at the end (29 bits, and one bit for
  [Noot Noot mode](divergence-noot-config.md)). It is only written when at least one of those skins
  or that mode is enabled. There is no `-` before it,
  because the GUI's seed detection would cut the string off there.

`RandoConfig.LatestVersion` is still 8. Raising it would make every existing seed be rejected.

## Compatibility

| Case | Result |
|---|---|
| Old string, this fork | Same settings. Skins 35-63 are disabled. |
| No skin above 34 enabled | The string is identical to upstream's. |
| Skin above 34 enabled, read by upstream | Upstream ignores the extra digits, so those skins are lost. |
| Fewer than 6 extra digits at the end | Ignored, as before. |

Upstream treats skins missing from the list as enabled when writing. That still applies to
skins 0-34, but not to 35-63, so a default config leaves those disabled until they are selected.

As before, a string stores positions in the skin list, not names. Installing or removing skins
can change which skin a position refers to. Skins past position 63 cannot be saved.
