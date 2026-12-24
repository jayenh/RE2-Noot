# EMD comparison with the Christmas reference

`EmdCompare.Compare` in `tools/NootRender/EmdCompare.cs` compares a skin's EMD with the Christmas
EMD it was fitted to. It takes two paths, or two files' bytes, and returns a list of differences,
each with the section, mesh part or animation, what was counted, both counts, a verdict and a
message. There is no command for it yet.

`EmdCompare.Bosses` lists each boss skin with its reference, read from
`tools/noot/build-bosses.sh`.

| Section | What is counted |
|---|---|
| all | Number of sections, and bytes in each |
| `emr0` to `emr2` | Bones, key frames and bytes in a key frame |
| `edd0` to `edd2` | Animations, and frames in each |
| `mesh` | Parts, and vertices, triangles and quads in each |
| `morph` | Which parts morph, bytes of bone positions, and each part's sets and vertices |

| Verdict | Meaning |
|---|---|
| `Expected` | The mesh's size, vertices or polygons differ |
| `Unexpected` | Anything else differs, including the number of mesh parts |
| `Error` | A morph does not fit the skin's mesh or its own section, or a section of either file cannot be read |

Only sizes and counts are compared, so data that changed without changing size is not reported.
