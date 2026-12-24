"""Checks that docs/noot/mesh-size-results.md matches the committed validation report."""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
NOOT = ROOT / "docs" / "noot"
RESULTS = NOOT / "mesh-size-results.md"
REPORT = NOOT / "boss-emd-validation-report.md"

ROW = re.compile(r"^\| ([^|]+?) \| (\d+) \| (\d+) \| (\d+) \| ([^|]+?) \|$", re.MULTILINE)
MESH = re.compile(r"(\d+) / (\d+) /")
SKINS = ["Birkin 1", "Birkin 2", "Birkin 4", "Birkin 5", "Alligator", "Ivy"]


def report_mesh_bytes():
    """Return {skin: [(ours, reference), ...]} from the report's summary table."""
    found = {}
    for line in REPORT.read_text(encoding="utf-8").splitlines():
        cells = [c.strip() for c in line.strip("|").split("|")]
        if len(cells) != 6 or cells[0] in ("Skin", "---"):
            continue
        pairs = [(int(a), int(b)) for a, b in MESH.findall(cells[5])]
        if pairs:
            found[cells[0]] = pairs
    return found


def results_rows():
    """Return {skin: (new, reference, under_or_over)} for each row of the results page."""
    rows = {}
    for skin, _old, new, ref, under_over in ROW.findall(RESULTS.read_text(encoding="utf-8")):
        name = skin.split(" (")[0].strip()
        rows[skin.strip()] = (int(new), int(ref), under_over.strip(), name)
    return rows


def test_results_match_report():
    report = report_mesh_bytes()
    rows = results_rows()
    assert rows, "no rows in mesh-size-results.md"
    for name in SKINS:
        assert name in report, name
    for label, (new, ref, _, name) in rows.items():
        assert (new, ref) in report[name], label


def test_every_skin_has_a_row():
    names = {name for *_, name in results_rows().values()}
    assert set(SKINS) <= names


def test_under_or_over_agrees_with_sizes():
    for label, (new, ref, under_over, _) in results_rows().items():
        diff = ref - new
        if diff >= 0:
            assert under_over == f"Under by {diff}", label
        else:
            assert under_over == f"Over by {-diff}", label


def test_page_is_linked_from_index():
    index = (NOOT / "README.md").read_text(encoding="utf-8")
    assert "(mesh-size-results.md)" in index


def test_page_says_not_tried_in_game():
    text = RESULTS.read_text(encoding="utf-8")
    assert "not been tried in the game" in text
