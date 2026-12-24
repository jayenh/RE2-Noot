"""Repaints the [NOOT] Pingu Birkin TIMs from the Christmas TIMs.

Usage: repaint_birkin.py

Each output takes everything but its palette colours from the Christmas TIM. The colours come
from the mapping of the same name in birkin-palettes/; see docs/noot-birkin-repaint.md.
"""
import tim_palette_remap
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
XMAS = ROOT / "Christmas Files/DATAPACKS/XmasEdition/data/re2/emd"
NOOT = ROOT / "Noot Files/DATAPACKS/NootEdition/data/re2/emd"
MAPPINGS = Path(__file__).resolve().parent / "birkin-palettes"

# (Christmas TIM, [NOOT] TIM, mapping), for forms 0x30, 0x31, 0x33 and 0x34.
SKINS = [
    ("[XMAS] Mutant Santa 1/em030.TIM", "[NOOT] Pingu Birkin 1/EM030.TIM", "em030.json"),
    ("[XMAS] Mutant Santa 2/em031.TIM", "[NOOT] Pingu Birkin 2/EM031.TIM", "em031.json"),
    ("[XMAS] Mutant Santa 3/EM033.TIM", "[NOOT] Pingu Birkin 4/EM033.TIM", "em033.json"),
    ("[XMAS] Mutant Santa 4/em034.TIM", "[NOOT] Pingu Birkin 5/EM034.TIM", "em034.json"),
]


def main():
    for source, output, mapping in SKINS:
        tim_palette_remap.main([str(XMAS / source), str(NOOT / output), str(MAPPINGS / mapping)])


if __name__ == "__main__":
    main()
