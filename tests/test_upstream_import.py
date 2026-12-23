"""Checks that the plain copy of biorand/classic stays complete and recorded."""
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent


def test_upstream_is_recorded():
    text = (ROOT / "UPSTREAM.md").read_text(encoding="utf-8")
    assert "https://github.com/biorand/classic" in text
    assert "1e6f5d75044675879aa1efd33da9a276f2664783" in text


def test_license_and_upstream_readme_are_present():
    assert (ROOT / "LICENSE").read_text(encoding="utf-8-sig").startswith("MIT License")
    assert (ROOT / "docs" / "UPSTREAM-README.md").is_file()


def test_former_submodules_are_plain_folders():
    for name in ("biohazard-utils", "Ps2IsoTools"):
        assert any((ROOT / name).iterdir())
        assert not (ROOT / name / ".git").exists()
