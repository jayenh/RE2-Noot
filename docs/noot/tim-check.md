# TIM check

`TimCheck.Run(tim, reference)` in `tools/NootRender/TimCheck.cs` checks that a skin's TIM
agrees with itself, so that a bad texture can be ruled in or out without the game (for the
Birkin graphics freeze). There is no command for it yet.

It returns all the findings it can, each with a check name, a message and a severity.

| Check | Severity | Reported when |
|---|---|---|
| `magic` | error | The first word is not `0x10` |
| `flags` | error | The TIM is not 4 or 8 bits per pixel, or has no CLUT |
| `clut-length` | error | The CLUT block length is not 12 + width x height x 2 |
| `colour-count` | error | A palette is not 16 colours at 4 bits, or 256 at 8 |
| `palette-count` | error | The palettes the CLUT block has room for differ from its height |
| `pixel-length` | error | The pixel block length is not 12 + width in 16-bit words x height x 2 |
| `file-size` | error | The file is cut short, or has bytes after the last block |
| `reference-width`, `reference-height`, `reference-depth`, `reference-palettes` | warning | The value differs from the reference TIM's, such as the Christmas skin's |
| `reference` | warning | The reference TIM cannot be read |

Blocks are found by their stored lengths, as a reader of the file would find them. One wrong
length can therefore cause further findings after it; fix the first one first. If the file is
too short to hold the next block header, checking stops there.
