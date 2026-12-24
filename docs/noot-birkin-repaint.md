# [NOOT] Pingu Birkin colours

The `[NOOT] Pingu Birkin 1`, `2`, `4` and `5` skins use the Christmas EMDs, so their TIMs are
the Christmas TIMs with only the palettes changed. To regenerate them:

```
python tools/noot/repaint_birkin.py
```

The mappings are in `tools/noot/birkin-palettes/`, in the format of
`tools/noot/tim_palette_remap.py`. Everything starts black; rules then pick out the white trim
and fur, and the face. Single palette entries (`palette` and `index`) set the boots, the limb
ends of form 0x34, the face of form 0x33 and the eyes.

A palette entry colours every pixel that uses it, so a single entry can also show elsewhere on
the same page. Form 0x33 has goggles and no eye entries of its own, so its eyes are unchanged
in shape and drawn dark.

To check a change, give `tim_palette_remap.py --report` the Christmas TIM, or render a skin
folder with `tools/NootRender`.
