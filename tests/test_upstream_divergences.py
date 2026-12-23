"""Checks that UPSTREAM.md and the Noot docs index link to files that exist."""
import re
from pathlib import Path
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parent.parent
LINK = re.compile(r"\[[^\]]*\]\(([^)\s]+)\)")


def slugify(heading):
    text = heading.strip().lower()
    text = re.sub(r"[^\w\- ]", "", text)
    return text.replace(" ", "-")


def anchors(text):
    return {slugify(line.lstrip("#")) for line in text.splitlines() if line.startswith("#")}


def local_links(path):
    for target in LINK.findall(path.read_text(encoding="utf-8")):
        if "://" in target or target.startswith("mailto:"):
            continue
        yield target


def test_upstream_divergences_section_exists():
    text = (ROOT / "UPSTREAM.md").read_text(encoding="utf-8")
    assert "## Divergences from upstream" in text
    assert "## Christmas pack" in text
    assert "moddb.com/addons/biorand-christmas-edition-datapack-version-for-biorand-33" in text


def test_upstream_links_resolve():
    path = ROOT / "UPSTREAM.md"
    own_anchors = anchors(path.read_text(encoding="utf-8"))
    for target in local_links(path):
        file_part, _, fragment = target.partition("#")
        if not file_part:
            assert fragment in own_anchors, target
            continue
        resolved = ROOT / unquote(file_part)
        assert resolved.exists(), target
        if fragment and resolved.suffix == ".md":
            assert fragment in anchors(resolved.read_text(encoding="utf-8")), target


def test_noot_index_links_resolve_and_cover_every_doc():
    index = ROOT / "docs" / "noot" / "README.md"
    links = set()
    for target in local_links(index):
        resolved = (index.parent / unquote(target.partition("#")[0])).resolve()
        assert resolved.exists(), target
        links.add(resolved)
    for doc in (ROOT / "docs" / "noot").glob("*.md"):
        if doc.name != "README.md":
            assert doc.resolve() in links, doc.name
