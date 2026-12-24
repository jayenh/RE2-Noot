# Noot Noot bosses setting

`RandoConfig.NootNootBosses` is the setting for the "NOOT NOOT BOSSES" checkbox. It is off by
default. Nothing reads it yet, so it does not change what the randomiser does, and there is no
GUI or CLI control for it. It is independent of `NootNootMode`.

## Format

The optional 6-digit block at the end of a config string is full: 29 bits for skins 35-63 and one
for `NootNootMode` (see [divergence-skin-limit.md](../divergence-skin-limit.md) and
[divergence-noot-config.md](../divergence-noot-config.md)). This setting is one more digit after
that block:

| `NootNootMode` | `NootNootBosses` | End of a default config string |
|---|---|---|
| off | off | nothing added |
| on | off | `00000H` |
| off | on | `0000001` |
| on | on | `00000H1` |

- When the setting is on, the block is always written, even if it is all zeros, followed by `1`.
- When it is off, the digit is not written.
- When reading, only `1` turns the setting on. A missing digit or any other value means off, so
  most stray characters typed after a seed are still ignored.

`RandoConfig.LatestVersion` is still 8. Raising it would make every existing seed be rejected.

## Compatibility

| Case | Result |
|---|---|
| Old string, with or without the block | Same settings. The setting is off. |
| Setting off | The string is identical to the one written before this change. |
| Setting on, read by upstream or an older build of this fork | The extra digit is ignored. Other settings are read as that build read them before. |

`Clone`, `WithSeed` and `WithPlayerScenario` copy a config through its string, so they keep the
setting.
