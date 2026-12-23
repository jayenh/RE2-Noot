# Divergence from upstream: Noot Noot mode setting

This fork adds `RandoConfig.NootNootMode`, which upstream BioRand does not have. It is off by
default. Nothing reads it yet, so it does not change what the randomiser does.

## Format

The flag is the last bit of the optional 6-digit block described in
[divergence-skin-limit.md](divergence-skin-limit.md): 29 bits for skins 35-63, then this one.
The block is written when the flag is on or one of those skins is enabled.

`RandoConfig.LatestVersion` is still 8, for the reason given there.

## Compatibility

| Case | Result |
|---|---|
| Old string, with or without the extra block | Same settings. The flag is off. |
| Flag off | The string is identical to the one written before this change. |
| Flag on, read by upstream or an older build of this fork | The flag is ignored. Other settings are read as before. |

`Clone`, `WithSeed` and `WithPlayerScenario` copy a config through its string, so they keep the flag.
`RandoConfig` has no equality code of its own.
The block has no spare bits left, so the next new setting needs another place.
