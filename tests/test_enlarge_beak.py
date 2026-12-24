"""The crow's Pingu source differs from the dog only in the size of the beak."""
import struct
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PINGU = ROOT / "Christmas Files/DATAPACKS/XmasEdition/data/re2/emd/[XMAS] Pingu/EM020.EMD"


def head_vertices(data):
    directory = struct.unpack_from("<I", data, 0)[0]
    base = struct.unpack_from("<I", data, directory + 7 * 4)[0] + 12
    offset, count = struct.unpack_from("<2I", data, base)
    return [struct.unpack_from("<3h", data, base + offset + i * 8) for i in range(count)]


def test_enlarge_beak_grows_only_the_beak_forward(tmp_path):
    output = tmp_path / "EM020.EMD"
    subprocess.run(
        [sys.executable, str(ROOT / "tools/noot/enlarge-beak.py"), str(PINGU), str(output), "1.2"],
        check=True,
    )
    before, after = PINGU.read_bytes(), output.read_bytes()
    old, new = head_vertices(before), head_vertices(after)
    changed = [i for i, (a, b) in enumerate(zip(old, new)) if a != b]

    assert len(before) == len(after)
    assert 0 < len(changed) <= 39  # the beak has 39 of the head's 190 vertices
    assert max(v[0] for v in new) > max(v[0] for v in old)
    assert min(v[0] for v in new) == min(v[0] for v in old)
