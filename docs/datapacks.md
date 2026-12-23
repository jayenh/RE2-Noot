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
