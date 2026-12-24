# EMD structure check

`EmdStructure.Validate` in `tools/NootRender/EmdStructure.cs` looks for structural errors in an
RE2 EMD without running the game. It takes a path or the file's bytes and returns every finding,
each with a check name, section, mesh part, message and severity. It does not stop at the first
problem. There is no command for it yet.

| Check | What is wrong |
|---|---|
| `offset` | The directory or a section offset is outside the file, not 4-byte aligned, or overlaps what comes before. Bytes after the directory are a warning |
| `mesh` | The mesh's lists of objects, vertices, normals or polygons do not fit in the section |
| `polygon-index` | A polygon's vertex or normal index is not below the part's count |
| `morph-reference` | A morph moves more vertices than its part has, names a part the mesh lacks, or runs past the morph section |
| `bone-count` | Key frames or morph bone positions are not for the skeleton's number of bones, or an animation uses a key frame that does not exist. A cut short last key frame is a warning |

Two cases are allowed because the Christmas pack needs them:

- The third animation set can be for 15 bones, the player's, instead of the creature's.
- A morph of a part that has only one vertex is a warning. `[XMAS] Yeti` hides the licker's
  tongue this way.

All sections of the Christmas EMDs start on a multiple of 4.

## Morph section

Worked out from the Christmas EMDs, as `MorphData` only reads part of it. All values are 32 bit:

1. A bit mask of the mesh parts that morph.
2. The offset and length of one set of bone positions (6 bytes a bone, padded to 4).
3. For each bit of the mask, lowest first: the offset of the part's sets, the length of one set,
   the number of sets less one (`n`), then `n` more words of unknown use.

## Results

No `[NOOT]` or `[XMAS]` EMD in the repository has an error. So the check has not found the cause
of the graphics freeze. It does not look at TIMs, or at limits the game may have that the file
format does not show, such as the size of a model in memory.
