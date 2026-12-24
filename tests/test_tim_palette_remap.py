"""The palette remap tool changes CLUT colours and nothing else."""
import json
import struct
import subprocess
import sys
from pathlib import Path

import pytest

ROOT = Path(__file__).resolve().parent.parent
TOOL = ROOT / "tools/noot/tim_palette_remap.py"

RED = 0x001F  # #FF0000
HALF_RED = 0x0010  # #840000
BLUE = 0x7C00  # #0000FF
ORANGE = 0x123D  # #F08C1E at 5 bits a channel
BLACK = 0x0842  # #141414 at 5 bits a channel
EVERYTHING = {"rgb": {}, "target": "orange"}


def make_tim(flags, entries, palettes=2):
    colours = 16 if flags == 8 else 256
    clut = list(entries) + [0] * (colours * palettes - len(entries))
    pixels = bytes(range(64))
    return (
        struct.pack("<2I", 0x10, flags)
        + struct.pack("<I4H", 12 + len(clut) * 2, 0, 480, colours, palettes)
        + struct.pack(f"<{len(clut)}H", *clut)
        + struct.pack("<I4H", 12 + len(pixels), 0, 0, 8, 4)
        + pixels
    )


def run(tmp_path, tim, rules, *options):
    source, output, mapping = tmp_path / "in.tim", tmp_path / "out.tim", tmp_path / "map.json"
    source.write_bytes(tim)
    mapping.write_text(json.dumps(rules))
    result = subprocess.run(
        [sys.executable, str(TOOL), str(source), str(output), str(mapping), *options],
        check=True, capture_output=True, text=True,
    )
    return output.read_bytes(), result.stdout


def entry(tim, palette, index):
    colours = struct.unpack_from("<H", tim, 16)[0]
    return struct.unpack_from("<H", tim, 20 + (palette * colours + index) * 2)[0]


@pytest.mark.parametrize("flags", [8, 9])
def test_only_the_colours_change(tmp_path, flags):
    colours = 16 if flags == 8 else 256
    before = make_tim(flags, [RED] * (colours * 2))
    after, _ = run(tmp_path, before, [EVERYTHING])
    end = 20 + colours * 2 * 2

    assert len(after) == len(before)
    assert after[:20] == before[:20]  # CLUT size and palette count
    assert after[end:] == before[end:]  # image block
    assert entry(after, 1, colours - 1) == ORANGE


def test_stp_and_transparent_entries_are_kept(tmp_path):
    rules = [EVERYTHING, {"palette": 0, "index": 0, "target": "white"}]
    after, _ = run(tmp_path, make_tim(8, [0, RED | 0x8000, 0x8000]), rules)

    assert entry(after, 0, 0) == 0
    assert entry(after, 0, 1) == ORANGE | 0x8000
    assert entry(after, 0, 2) == 0x8000  # semi-transparent black


def test_opaque_black_does_not_become_transparent(tmp_path):
    after, _ = run(tmp_path, make_tim(8, [RED]), [{"rgb": {}, "target": "pupil"}])

    assert entry(after, 0, 0) == 0x0421


def test_shades_keep_their_relative_brightness(tmp_path):
    after, _ = run(tmp_path, make_tim(8, [RED, HALF_RED]), [EVERYTHING])

    assert entry(after, 0, 0) == ORANGE
    assert entry(after, 0, 1) == 15 | 9 << 5 | 2 << 10  # 132/255 of #F08C1E


def test_later_rules_and_explicit_entries_win(tmp_path):
    rules = [
        {"rgb": {"r": [100, 255]}, "target": "orange"},
        {"hsv": {"h": [340, 20], "v": [0.9, 1]}, "target": "black"},  # hue wraps through red
        {"palette": 1, "index": 0, "target": "#0000FF"},
    ]
    after, _ = run(tmp_path, make_tim(8, [RED, HALF_RED, BLUE] + [0] * 13 + [HALF_RED]), rules)

    assert entry(after, 0, 0) == BLACK
    assert entry(after, 0, 1) == 15 | 9 << 5 | 2 << 10
    assert entry(after, 0, 2) == BLUE  # no rule matches
    assert entry(after, 1, 0) == BLUE  # exactly the target, not shaded


def test_report_lists_every_entry(tmp_path):
    _, report = run(tmp_path, make_tim(8, [RED | 0x8000]), [EVERYTHING], "--report")
    lines = report.splitlines()

    assert len(lines) == 32
    assert lines[0] == "palette 0 index 0: #FF0000 STP -> #EF8C21 STP"
    assert lines[1] == "palette 0 index 1: transparent -> transparent"


@pytest.mark.parametrize("rule", [
    {"target": "black"},
    {"palette": 2, "index": 0, "target": "black"},
    {"rgb": {"red": [0, 1]}, "target": "black"},
])
def test_bad_rules_are_rejected(tmp_path, rule):
    with pytest.raises(subprocess.CalledProcessError):
        run(tmp_path, make_tim(8, [RED]), [rule])
    assert not (tmp_path / "out.tim").exists()
