# Noot Noot mode toggle in the options panel

Noot Noot mode is a checkbox in the options panel and a flag on the CLI. It is off by default.
Nothing in the randomiser reads it yet, so turning it on does not change the output.

## Options panel

The diagrams are schematic, not to scale. Before, the middle row of the panel had three columns. The first held the **Enemy Skins**
group, which is hidden for RE3.

```
+-----------------------------+  +-----------------------------+  +----------------------+
| [x] Enemy Skins             |  | [x] Randomize Music         |  | [x] Randomize NPCs   |
|   [x] Skin 1                |  |   ...                       |  |   ...                |
|   [ ] Skin 2                |  |                             |  |                      |
+-----------------------------+  +-----------------------------+  +----------------------+
```

After, a **Noot Noot mode** checkbox sits directly under the Enemy Skins group, in the same
column. It is unticked by default. It has the tooltip "Replace every creature enemy with Pingu
and Pingu sounds. Story characters are unchanged." It is hidden for RE3, along with the skins
group.

```
+-----------------------------+  +-----------------------------+  +----------------------+
| [x] Enemy Skins             |  | [x] Randomize Music         |  | [x] Randomize NPCs   |
|   [x] Skin 1                |  |   ...                       |  |   ...                |
|   [ ] Skin 2                |  |                             |  |                      |
+-----------------------------+  +-----------------------------+  +----------------------+
[ ] Noot Noot mode
```

Nothing else in the panel has moved, been renamed or been removed.

A screenshot was not taken, because the GUI is a Windows WPF app and this change was made on
Linux. Replace the diagrams above with real before and after screenshots when the GUI is run
on Windows.

## CLI

```
biorand-cli [-s seed] [-i input] [-o output] [-f] [--noot]
```

`--noot` sets `NootNootMode` to true for the run. Without it, the setting is whatever the seed
or saved configuration already holds, which is off by default.
