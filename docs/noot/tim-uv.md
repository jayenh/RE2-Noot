# Pingu's texture

How the Pingu texture is laid out, why fitted skins could turn white, and how to check one.
The fitter itself is described in [Pingu fitter](fitter.md).

## Regions

`EM020.TIM` is 256 x 256 at 8 bits per pixel, with two palettes. A texture page is 128 pixels
wide, so it holds two. The mesh uses only page 0 with palette 0, where the colours are plain
bands:

| Region | U | V | Colour |
|---|---|---|---|
| Body: head, back and wings | 0-127 | 0-170 | Black `#080000` |
| Left eye, drawn on the body | 28-48 | 23-43 | White ring, black pupil |
| Right eye, drawn on the body | 75-96 | 23-44 | White ring, black pupil |
| Belly | 0-127 | 171-218 | White `#FFFFFF` |
| Beak and feet | 0-127 | 219-255 | Orange `#FF6300` |

These are constants in `tools/NootFit/PinguTexture.cs`.

Page 1 is blank: one flat colour, black in palette 0 and **white in palette 1**. Palette 1 also
turns the black of page 0 white.

## What went wrong

The fitted UVs, page, palette and pixels were all correct. Read as the mesh asks, a skin made
before this fix has the right colours.

The fault was in the rest of the TIM, which was copied from Pingu as it was. Drawn from page 1
with palette 1, every part is white, feet included, which is the look that was reported.
Zombies normally use that pair for much of their body. Skins for creatures with three or four
pages (0x12, 0x1E and 0x1F among the zombies) had no pages 2 and 3 at all.

So the likely cause is that the game picks the page and palette of some creatures itself,
whatever the mesh says. This has not been confirmed in the game. BioRand's own
`Re2EnemyHelper.CreateZombie` points the same way, as it copies texture pages over each other
when it makes a zombie.

## The fix

The output TIM now has the target's full width and all its palettes. Every page is a copy of
Pingu's page 0 and every palette a copy of palette 0, so a part has the same colours whichever
ones it is drawn with. The mesh and its UVs have not changed.

| Depth | Handling |
|---|---|
| Output | Always 8 bits per pixel, which is what the Pingu mesh asks for |
| 8-bit target | Same size and number of palettes |
| 4-bit target | Fills the same video memory, so half as many pixels across. A page is 256 pixels at 4 bits and 128 at 8 |
| 4-bit Pingu TIM | Refused |

Skins generated before the fix need to be regenerated to get it, with the scripts in
`tools/noot`.

## Checking a skin

```
dotnet run --project tools/NootFit -- --audit <EMD> --tim <TIM> [--page <number>]
```

For each part this prints its UV bounds, the page and palette used, the average colour, and the
average in each region above. The regions only mean something for Pingu models. `--page 1`
samples page 1 with palette 1 instead of what the mesh asks for, to show what the game would
draw from there.

| Part | Dog `EM020` | Old zombie `EM010` | Old zombie, `--page 1` | New zombie, any page |
|---|---|---|---|---|
| Head | body `#080000`, beak `#FF6300` | same | `#FFFFFF` | same as the dog |
| Trunk | body `#080000`, belly `#FFFFFF` | same | `#FFFFFF` | same as the dog, but white only on the bone that has the belly patch |
| Feet | `#FF6300` | same | `#FFFFFF` | same as the dog |
| Limbs | body `#080000` | same | `#FFFFFF` | same as the dog |
