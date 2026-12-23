#!/usr/bin/env python3
"""Copy the audio sources AS-IS from the reference repos into DuneRepro.Audio.

Scope (project decision): only the OPL device code and the audio backend.
  * Spice86  -> src\\Spice86.Core\\Emulator\\Devices\\Sound  (OPL subset only:
    Opl3Fm, the AdlibGoldOpl enhanced path, its YM7128B chip dependency and
    the device infrastructure they need; SoundBlaster / Midi / PcSpeaker /
    Gravis are NOT imported - they are not OPL supporting code and would drag
    in MeltySynth / Mt32emu / DMA / Timer dependencies).
  * Spice86.Audio -> src\\Spice86.Audio  (entire project, as-is).

CPU State / IOPortDispatcher / IEmulatedClock / IPauseHandler /
AudioRuntimeOptions / BitWidth / PortDirection / PortWrapperAttribute are
OUT of scope (no CPU, PIC/PIT or VM emulation in this project). The copied
code references them, so DuneRepro.Audio\\Compat\\BoundaryShims.cs provides
minimal contract-only shims in the same namespaces - hand-written, NOT copies.

Usage:
  python copy_audio_sources.py            # copy + refresh Copied\\manifest.json
  python copy_audio_sources.py --verify  # detect drift from the reference sources
"""
import hashlib
import json
import os
import sys

SPICE_CORE_SOUND = r"C:\Users\noalm\source\repos\Spice86\src\Spice86.Core\Emulator\Devices\Sound"
SPICE_AUDIO = r"C:\Users\noalm\source\repos\Spice86.Audio\src\Spice86.Audio"
DST = r"C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro.Audio\Copied"

# Devices.Sound files that make up the OPL device (imported as-is).
DEVICES_SOUND_FILES = [
    "Opl3Fm.cs",
    "OplMode.cs",
    "ChannelFeature.cs",
    "SoftwareMixer.cs",
    "SoundChannel.cs",
    "SoundChannelSettings.cs",
    "StereoLine.cs",
    "ISoundChannelCreator.cs",
    "IMixerQueueNotifier.cs",
    "IAudioQueueDevice.cs",
    # Opl3Ports.cs is NOT imported: it is CfgCpu plumbing (its [PortWrapper]
    # attributes and its only consumer, ReverseEngineer\CSharpOverrideHelper,
    # belong to the cfgcpu stack this project does not import). The demo wiring
    # talks to Opl3Fm (an IIOPortHandler) directly.
]
# Entire sub-folders imported as-is (OPL Gold enhanced signal path; the Gold
# SurroundProcessor instantiates Ym7128BChip, so the YM7128B chip sources are
# OPL-Gold supporting device code).
DEVICES_SOUND_DIRS = ["AdlibGoldOpl", "YM7128B"]


def sha256_of(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def collect():
    """Yield (src_abs, dst_rel) pairs for every as-is source file."""
    pairs = []
    for name in DEVICES_SOUND_FILES:
        src = os.path.join(SPICE_CORE_SOUND, name)
        pairs.append((src, os.path.join("DevicesSound", name)))
    for d in DEVICES_SOUND_DIRS:
        for root, _dirs, files in os.walk(os.path.join(SPICE_CORE_SOUND, d)):
            for name in sorted(files):
                if name.endswith(".cs"):
                    src = os.path.join(root, name)
                    rel = os.path.relpath(src, SPICE_CORE_SOUND)
                    pairs.append((src, os.path.join("DevicesSound", rel)))
    for root, _dirs, files in os.walk(SPICE_AUDIO):
        for name in sorted(files):
            if name.endswith(".cs"):
                src = os.path.join(root, name)
                rel = os.path.relpath(src, SPICE_AUDIO)
                pairs.append((src, os.path.join("Spice86.Audio", rel)))
    return pairs


def verify(manifest_path):
    if not os.path.exists(manifest_path):
        print(f"FAIL: no manifest at {manifest_path}")
        return 1
    manifest = json.load(open(manifest_path, encoding="utf-8"))
    drift = 0
    for rel, entry in sorted(manifest.items()):
        src = entry["src"]
        if not os.path.exists(src):
            print(f"DRIFT (source gone): {rel} <- {src}")
            drift += 1
            continue
        actual = sha256_of(src)
        if actual != entry["sha256"]:
            print(f"DRIFT (changed): {rel} <- {src}")
            drift += 1
    if drift:
        print(f"FAIL: {drift} file(s) drifted from the reference sources.")
        return 1
    print(f"OK: all {len(manifest)} copied files match the reference sources.")
    return 0


def copy_all():
    pairs = collect()
    manifest = {}
    for src, rel in pairs:
        dst = os.path.join(DST, rel)
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        with open(src, "rb") as fi, open(dst, "wb") as fo:
            fo.write(fi.read())
        manifest[rel] = {
            "src": src,
            "sha256": sha256_of(src),
            "bytes": os.path.getsize(src),
        }
    os.makedirs(DST, exist_ok=True)
    manifest_path = os.path.join(DST, "manifest.json")
    with open(manifest_path, "w", encoding="utf-8") as f:
        json.dump(dict(sorted(manifest.items())), f, indent=2)
    print(f"Copied {len(pairs)} files as-is -> {DST}")
    print(f"Manifest: {manifest_path}")
    return 0


if __name__ == "__main__":
    manifest_path = os.path.join(DST, "manifest.json")
    if "--verify" in sys.argv:
        sys.exit(verify(manifest_path))
    sys.exit(copy_all())