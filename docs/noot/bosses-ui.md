# NOOT NOOT BOSSES toggle in the options panel and CLI

NOOT NOOT BOSSES is a checkbox in the options panel and a flag on the CLI. It sets
`RandoConfig.NootNootBosses`, which is off by default. Its tooltip is "Replace the Tyrant, G and
Birkin bosses with Pingu and Pingu sounds." It is separate from the Noot Noot mode checkbox
(see [ui.md](ui.md)), which stays as it was. The randomiser's use of the setting is described in
[bosses-config.md](bosses-config.md).

## Options panel

The checkbox sits under the **Noot Noot mode** checkbox, in the same column, inside the Enemy
Skins `GrowlessContainer`. It is hidden for RE3, along with the skins group and Noot Noot mode.

```
+-----------------------------+
| [x] Enemy Skins             |
|   [x] Skin 1                |
|   [ ] Skin 2                |
+-----------------------------+
[ ] Noot Noot mode
[ ] NOOT NOOT BOSSES
```

The column is a `Grid` with three rows (`biorand/MainWindow.xaml`):

- Row 0 (`*`): the **Enemy Skins** group (`chkEnemySkins`) with its list (`listEnemySkins`). It
  fills the remaining height and scrolls, so the list keeps its scroll bar.
- Row 1 (`Auto`): the **Noot Noot mode** checkbox (`chkNootNootMode`).
- Row 2 (`Auto`): the **NOOT NOOT BOSSES** checkbox (`chkNootNootBosses`), with
  `Margin="0,4,0,0"`, the same as row 1.

The checkbox is loaded from and saved to `RandoConfig.NootNootBosses` in
`biorand/MainWindow.xaml.cs`, in the same places as `chkNootNootMode`.

The layout has not yet been checked visually on Windows, because the GUI is a Windows WPF app and
this change was made on Linux. No screenshot was taken.

## CLI

```
biorand-cli [-s seed] [-i input] [-o output] [-f] [--noot] [--noot-bosses]
```

`--noot-bosses` sets `NootNootBosses` to true for the run (`biorand-cli/CliOptions.cs` and
`biorand-cli/BiorandCli.cs`). Without it, the setting is whatever the seed or saved configuration
already holds, which is off by default.
