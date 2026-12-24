# Noot Noot mode

`RandoConfig.NootNootMode` (see `ui.md` for the controls) turns every creature enemy except the
bosses into a Pingu with Pingu sounds. Bosses have their own setting, see
[bosses-mode.md](bosses-mode.md). It only changes models and sounds, so animations and behaviour are
those of the enemy being replaced. It applies to RE2 only.

## With the mode on

- Every creature ID from 0x10 to 0x3F, apart from the bosses, gets a skin from a folder whose name starts with
  `[NOOT]`. The enemy skin selection is ignored for these IDs, including `Original`.
- The exception is the dog (0x20), which gets `[XMAS] Pingu` and its sounds. Without that
  folder it gets a `[NOOT]` skin like the others.
- It applies even when random enemy skins are turned off.
- If several `[NOOT]` folders have the same ID, the seed picks one.
- An ID with no `[NOOT]` skin keeps its original look. The expected ones are listed in
  `known-gaps.md`.
- Story characters (ID 0x40 and up) and NPCs are chosen exactly as they would be with the
  mode off. With random enemy skins turned off, they are left alone.
- Sounds are the `enemyNN_i` files in the chosen folders, as for any other skin. See
  `sounds.md` for which folders have them.
- A story character skin cannot take a sound bank that those folders have sounds for.

## With the mode off

Nothing changes: the same seed and settings give the same result as before.
