"""Checks that docs/CI.md keeps up with the test projects in the repository."""
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent


def test_every_test_project_is_documented():
    text = (ROOT / "docs" / "CI.md").read_text(encoding="utf-8")
    projects = [p for p in ROOT.rglob("*Tests.csproj") if "node_modules" not in p.parts]
    assert projects
    for project in projects:
        assert project.stem in text, project.stem
