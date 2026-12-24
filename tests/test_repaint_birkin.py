import colorsys
import struct
import sys
from pathlib import Path

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "tools/noot"))
import repaint_birkin  # noqa: E402
import tim_palette_remap  # noqa: E402


@pytest.mark.parametrize("source, output, mapping", repaint_birkin.SKINS)
def test_only_the_clut_entries_differ_from_the_christmas_tim(source, output, mapping):
    before = (repaint_birkin.XMAS / source).read_bytes()
    after = (repaint_birkin.NOOT / output).read_bytes()
    start, colours, palettes = tim_palette_remap.read_clut(before)
    end = start + colours * palettes * 2

    assert len(after) == len(before)
    assert after[:start] == before[:start]
    assert after[end:] == before[end:]
    assert after[start:end] != before[start:end]

    # No saturated red or green of the suit and candy canes is left.
    for entry in struct.unpack(f"<{colours * palettes}H", after[start:end]):
        h, s, v = colorsys.rgb_to_hsv(*(c / 255 for c in tim_palette_remap.to_rgb(entry)))
        assert not (s > 0.9 and v > 0.5 and (h < 15 / 360 or 90 / 360 < h < 150 / 360))


def test_script_regenerates_the_committed_tims(tmp_path, monkeypatch):
    committed = [(repaint_birkin.NOOT / output).read_bytes() for _, output, _ in repaint_birkin.SKINS]
    for _, output, _ in repaint_birkin.SKINS:
        (tmp_path / output).parent.mkdir(parents=True)
    monkeypatch.setattr(repaint_birkin, "NOOT", tmp_path)

    repaint_birkin.main()

    assert [(tmp_path / output).read_bytes() for _, output, _ in repaint_birkin.SKINS] == committed
