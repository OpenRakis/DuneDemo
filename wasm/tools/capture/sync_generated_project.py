"""Sync the Spice86 CFG-generated dump into the GeneratedProject and build it.

The MCP `dump_all` tool re-scaffolds the GeneratedProject folder, including
rewriting Spice86.Generated.csproj with a `<PackageReference Include="Spice86"
Version="[16.1.0]" />` (published NuGet package). Per owner directive the DLL +
API source of truth is the local Spice86 **master** clone, so this script:

  1. copies the fresh generated sources from the dump identity folder into the
     GeneratedProject folder,
  2. rewrites the csproj reference block to a ProjectReference into the master
     clone (+ win-x64 native asset packages for the Avalonia/Skia path),
  3. builds the project in Release.

Usage:
  python -X utf8 wasm\\tools\\capture\\sync_generated_project.py [identity-prefix]

Defaults to the D6B6CFC5 identity (DUNEDEM.EXE run directly, no EMS).
"""
from __future__ import annotations

import re
import shutil
import subprocess
import sys
from pathlib import Path

REPO = Path(__file__).resolve().parents[3]  # ...\dunedemo
MASTER_REPO = REPO.parent / "Spice86-master"
IDENTITY_PREFIX = sys.argv[1] if len(sys.argv) > 1 else "D6B6CFC5"

REFS_BLOCK = """  <ItemGroup>
    <!-- Owner directive: DLL + API source of truth is the local Spice86 master
         clone, not the published NuGet package. Every dump_all re-scaffolds this
         file; re-run this script after each dump to restore this block. -->
    <ProjectReference Include="%(master_csproj)s" />
    <!-- Native libs for the Avalonia/Skia rendering path (master ships no win-x64 native assets). -->
    <PackageReference Include="SkiaSharp.NativeAssets.Win32" Version="4.159.0" />
    <PackageReference Include="HarfBuzzSharp.NativeAssets.Win32" Version="8.3.1.3" />
  </ItemGroup>
"""


def find_identity_dir() -> Path:
    matches = sorted(d for d in REPO.iterdir() if d.is_dir() and d.name.upper().startswith(IDENTITY_PREFIX.upper()))
    if len(matches) != 1:
        raise SystemExit(f"expected exactly one dump identity dir starting with {IDENTITY_PREFIX}, got {[m.name for m in matches]}")
    return matches[0]


def sync(identity: Path) -> Path:
    dump = identity / "spice86dumpCfgGeneratedOverrides"
    gp = identity / "GeneratedProject"
    if not dump.is_dir() or not gp.is_dir():
        raise SystemExit(f"missing dump or GeneratedProject under {identity}; run dump_all first")

    # 1. fresh generated sources + manifest
    for src in dump.iterdir():
        if src.suffix in (".cs", ".json"):
            shutil.copy2(src, gp / src.name)

    # 2. rewrite the csproj reference block (dump_all reverts it to the NuGet form)
    csproj = gp / "Spice86.Generated.csproj"
    text = csproj.read_text(encoding="utf-8")
    master_csproj = (MASTER_REPO / "src" / "Spice86" / "Spice86.csproj").as_posix()
    pattern = re.compile(r"(?s)  <ItemGroup>.*?</ItemGroup>\s*</Project>")
    if not pattern.search(text):
        raise SystemExit(f"could not locate the reference ItemGroup in {csproj}")
    text = pattern.sub(REFS_BLOCK % {"master_csproj": master_csproj} + "</Project>\n", text)
    csproj.write_text(text, encoding="utf-8")

    # 3. build
    result = subprocess.run(
        ["dotnet", "build", str(csproj), "-c", "Release", "--nologo", "-v", "q"],
        cwd=gp, capture_output=True, text=True,
    )
    tail = (result.stdout or "") + (result.stderr or "")
    print(tail[-2000:])
    if result.returncode != 0:
        raise SystemExit("build FAILED")
    print(f"OK: synced {dump.name} -> {gp.name} and built Release")
    return gp


if __name__ == "__main__":
    sync(find_identity_dir())