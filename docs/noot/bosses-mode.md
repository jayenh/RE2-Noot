# Noot Noot bosses

`RandoConfig.NootNootBosses` gives every boss its `[NOOT]` skin and Pingu sounds, whatever the
Enemy Skins selection says. It applies to RE2 only. It is stored as described in
[bosses-config.md](bosses-config.md). There is no GUI or CLI control for it yet.

The bosses are the Tyrant, G and Birkin forms: 0x27, 0x28, 0x2A-0x2C, 0x30-0x34, 0x36 and 0x37
(`Re2EnemyIds.Bosses`).

## The two options are independent

| `NootNootMode` | `NootNootBosses` | Bosses | Other creatures (0x10-0x3F) |
|---|---|---|---|
| off | off | Enemy Skins selection | Enemy Skins selection |
| on | off | Enemy Skins selection | `[NOOT]`, and `[XMAS] Pingu` for the dog |
| off | on | `[NOOT]` | Enemy Skins selection |
| on | on | `[NOOT]` | `[NOOT]`, and `[XMAS] Pingu` for the dog |

This changes the behaviour from issue #17, where Noot Noot mode also forced bosses. Turn both
options on to get that result.

## With `NootNootBosses` on

- It applies even when random enemy skins are turned off, and to bosses set to `Original`.
- A boss with no `[NOOT]` skin keeps its original look. Birkin 3 (0x32) is the only one, see
  [known-gaps.md](known-gaps.md).
- Bosses in every room get their [known sound bank](boss-sounds.md). A boss without one keeps the
  room's bank and is logged. Muted bosses (bank 0) stay muted.
- Story characters and NPCs are chosen as they would be with it off.

With both options off, the same seed and settings give the same result as before.
