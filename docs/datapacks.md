# Baked-in datapacks

Every build and publish of `biorand-cli` and the GUI (`biorand`) copies the repository's
datapacks into `datapacks/` in the output, so there is nothing to install by hand. The step is
in `datapacks.targets`, and only copies files that are newer.

| Source | Output |
|---|---|
| `Christmas Files/DATAPACKS/<name>/data/...` | `datapacks/<name>/...` |
| `Noot Files/DATAPACKS/<name>/data/...` | `datapacks/<name>/...` |

The `data/` level is dropped because BioRand reads a folder datapack from its root. Only zipped
datapacks have a `data/` level.

`Noot Files/DATAPACKS` is optional. Once it exists, the next build picks up its folders with no
build changes. Give its packs different folder names from the Christmas ones, or their files
will collide in the output.

The packs are large (about 1.3 GB at present), and the test project's output gets a copy too.
A build does not remove files from the output that have since been deleted from a pack.

## Which pack wins

If several packs have the same file, the first pack in alphabetical order is used. `NootEdition`
sorts before `XmasEdition`, so its files replace the Christmas ones. Packs in the user's own
`datapacks` folder come before all of these.

## Title pictures

`NootEdition` has the Christmas title pictures with "Christmas Edition" crossed out and
"NOOT NOOT" written in by hand. They are used whether or not Noot Noot mode is on.

| File in `NootEdition/data` | Where it shows |
|---|---|
| `re2/bg.png` and `re2/credits/common/data/title_bg.png` | RE2 title and game type screens |
| `re2/credits/common/data/open14.png` | RE2 opening |
| `re1/bg.png` | RE1 title and game type screens |

They are 320x240. BioRand draws its version at the top left and a QR code of the seed at the top
right of each `bg.png`, so keep those corners clear. The originals in `Christmas Files/` are
unchanged. Copying `XMAS ASSETS [RE1]` into an RE1 mod by hand puts the Christmas title back.
