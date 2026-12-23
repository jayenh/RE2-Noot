# Enemy inventory tool

`tools/NootInventory` reads the RE2 creature EMDs (IDs 0x10 to 0x3F) and groups them
by skeleton (same bone count and same parent for every bone).

```
dotnet run --project tools/NootInventory
```

This regenerates `docs/noot/enemy-inventory.json` and `.md` from the Christmas reskins.
`biorand-cli.Tests` fails if the committed files are out of date.

To read the original models from your own install instead:

```
dotnet run --project tools/NootInventory -- --game-dir <path>
```

It looks in `pl0/emd0` and `pl1/emd1`, directly in `<path>` or in its `data` folder.
The report goes to `docs/noot/game/`, or to the directory given with `--out`, so the
committed report is left alone.
