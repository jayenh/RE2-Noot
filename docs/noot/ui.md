# Noot Noot mode toggle in the options panel

Noot Noot mode is a checkbox in the options panel and a flag on the CLI. It is off by default.
The randomiser reads it: when it is on, `[NOOT]` skins are forced for creature enemies.
See [Randomiser](#randomiser).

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

The first column of the middle row is a `GrowlessContainer` holding a `Grid` with two rows
(`biorand/MainWindow.xaml`):

- Row 0 (`*`): the **Enemy Skins** group (`chkEnemySkins`) with its list (`listEnemySkins`). It
  fills the remaining height and scrolls, like the NPC and music lists.
- Row 1 (`Auto`): the **Noot Noot mode** checkbox (`chkNootNootMode`). It stays visible below the
  list.

An earlier version wrapped the skins list in a `StackPanel`. A `StackPanel` gives its children
unlimited height, so the list stopped scrolling and pushed the checkbox out of view.

The layout has not yet been checked visually on Windows, because the GUI is a Windows WPF app and
this change was made on Linux. No screenshot was taken. Replace the diagrams above with real
before and after screenshots when the GUI is run on Windows.

## Randomiser

`IntelOrca.Biohazard.BioRand/RE2/Re2Randomiser.cs` and `IntelOrca.Biohazard.BioRand/BaseRandomiser.cs`
read `NootNootMode`. When it is on, `[NOOT]` skins are forced for creature enemies. In
`BaseRandomiser.cs` it also turns on enemy skin randomisation for RE2. Story characters are
unchanged.

## CLI

```
biorand-cli [-s seed] [-i input] [-o output] [-f] [--noot]
```

`--noot` sets `NootNootMode` to true for the run. Without it, the setting is whatever the seed
or saved configuration already holds, which is off by default.
