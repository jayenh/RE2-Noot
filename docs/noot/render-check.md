# Render check

`tools/NootRender` shows what a skin looks like in motion without the game, and scores how
much it looks like the Pingu dog (`[XMAS] Pingu/EM020.EMD`). From the repository root:

```
dotnet run --project tools/NootRender -- --skin "<skin folder>" --out <directory>
```

For every `EM0xx.EMD` in the skin folder, with its `EM0xx.TIM`, it writes `EM0xx-side.png`
and `EM0xx-front.png`, and adds a line to `report.txt` (also printed). It exits with 1 if any
model fails or cannot be rendered.

EM020 itself, from the side and the front:

![EM020 from the side](../images/noot-render-check/EM020-side.png)
![EM020 from the front](../images/noot-render-check/EM020-front.png)

## Pose and render

- The frame is the middle one of the first animation whose key frames change their horizontal
  speed, which is taken to be a walk or move. If none does, animation 0 is used. One that
  shows the body upside down, such as the G Embryo's roll, is only used if there is no other.
  EMD files do not name their animations, so check the pose named in the report if a render
  looks odd.
- The textured mesh is drawn in software, unlit and without perspective, on a grey
  background. Parts under 4% of the largest part's size (specks on unused bones) are left out.
- Morph data (lickers, G and Birkin, among others) is not applied, except that `--morph <part>`
  also renders the G form 0x36 in each of its morph sets (see `likeness-bosses.md`).

## Score

Each pixel of both views together is counted:

| Colour | Rule (RGB, 0 to 255) |
|---|---|
| Black | Brightest channel below 80 |
| White | Brightest channel at least 160, and channels within a quarter of it |
| Orange | Red strongest, strong colour, hue of 15 to 50 degrees |

A model passes when all of these hold:

| Colour | EM020 | Passes when |
|---|---|---|
| Black | 69.2% | at least 54.2% (EM020 less 15 points) |
| White | 12.0% | no more than 22.0% (EM020 plus 10 points) |
| Orange | 18.5% | at least 3% |

The report also gives the height-to-width ratio of each view's silhouette. It does not affect
the result.
