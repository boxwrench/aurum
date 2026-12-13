"""Read-only source and handoff checks. Run with Python 3.9+."""
import filecmp
import re
import sys
from pathlib import Path
from urllib.parse import unquote, urlsplit

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT / "golden_knight"
ASSETS = GAME / "Courtyard/Assets"
EXPORTS = {
    "Aurum.fbx": "v7/Aurum.fbx",
    "Weave.png": "v7/Weave.png",
    "Baseline.fbx": "v6/Aurum.fbx",
}


def check():
    for version in ("v6", "v7"):
        for extension in ("blend", "glb", "fbx"):
            path = GAME / version / ("Aurum." + extension)
            if not path.is_file() or not path.stat().st_size:
                yield f"Missing or empty model: {path.relative_to(ROOT)}"
                continue
            with path.open("rb") as model:
                if model.read(64).startswith(b"version https://git-lfs.github.com/spec/"):
                    yield f"Run git lfs pull to restore {path.relative_to(ROOT)}"

    for dest, source in EXPORTS.items():
        a, b = GAME / source, ASSETS / "Knight" / dest
        if not (a.is_file() and b.is_file() and filecmp.cmp(a, b, shallow=False)):
            yield f"Missing or different: {source} and Assets/Knight/{dest}"

    for path in ["Foundry.unity", "Courtyard.cs", "Yard.cs", "Storm.cs",
                 "RelayHall.cs", "RelaySignal.cs", "PivotMotion.cs", "Resources/FlutedColumn.fbx",
                 "Phosphor.cs", "Resources/DejaVuSansMono.ttf", "Resources/DejaVuLicense.txt", "Resources/RelayOptics.shader",
                 "LorePalette.cs", "Resources/LoreCel.shader", "Resources/LorePlates.shader",
                 "Resources/LoreGlow.shader", "RouteCheck.cs", "FoundryBench.cs", "Editor/AurumSetup.cs", "Editor/LocalBuild.cs",
                 "Resources/Wet.shader", "Resources/Vapor.shader",
                 "Resources/Downpour.shader", "Resources/Patina.shader"]:
        if not (ASSETS / path).is_file():
            yield f"Missing Unity input: Assets/{path}"

    guids = {}
    for path in ASSETS.rglob("*"):
        if path.name.startswith("."):
            continue
        if path.suffix != ".meta":
            if not path.with_name(path.name + ".meta").is_file():
                yield f"Missing metadata: Assets/{path.relative_to(ASSETS)}"
            continue
        if not path.with_suffix("").exists():
            yield f"Orphan metadata: Assets/{path.relative_to(ASSETS)}"
        guid = re.search(r"^guid: ([a-f0-9]{32})$", path.read_text(), re.M)
        if not guid:
            yield f"Malformed GUID: Assets/{path.relative_to(ASSETS)}"
        elif guid[1] in guids:
            yield f"Duplicate GUID: {path} and {guids[guid[1]]}"
        else:
            guids[guid[1]] = path

    pages = [ROOT / "audio/README.md", ROOT / "README.md", ROOT / "CONTRIBUTING.md", GAME / "ROADMAP.md",
             GAME / "validation/README.md", GAME / "Courtyard/README.md", GAME / "v7/README.md", ROOT / "lookdev/README.md"]
    pages.extend((ROOT / "docs").rglob("*.md"))
    pages.append(GAME / "review.html")
    for page in pages:
        if not page.is_file():
            yield f"Missing page: {page.relative_to(ROOT)}"
            continue
        for line_no, line in enumerate(page.read_text().splitlines(), 1):
            pattern = r'(?:src|href|poster)="([^"]+)"' if page.suffix == ".html" else r"\]\(([^)]+)\)"
            for link in re.findall(pattern, line):
                target = urlsplit(link)
                if not target.scheme and not target.netloc and target.path:
                    if not (page.parent / unquote(target.path)).exists():
                        yield f"{page.relative_to(ROOT)}:{line_no}: missing {link}"


if __name__ == "__main__":
    failures = list(check())
    if failures:
        print(*failures, sep="\n", file=sys.stderr)
        sys.exit(1)
    print("Aurum source checks passed: exports, Unity inputs and metadata, local documentation and review links.")
