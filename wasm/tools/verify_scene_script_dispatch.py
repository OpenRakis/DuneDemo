"""Check bootstrap seeds and dispatch coverage for stored scene-script words."""

from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[2]
RUNTIME = ROOT / "wasm" / "DuneRepro" / "DuneRepro" / "Engine" / "Runtime"
SCRIPT_PATH = RUNTIME / "ScriptStoreData.cs"
SCENE_PATH = RUNTIME / "SceneSystem.cs"
MAIN_LOOP_PATH = ROOT / "wasm" / "DuneRepro" / "DuneRepro" / "Engine" / "Core" / "MainLoop.cs"
DEMO_RUNTIME_PATH = RUNTIME / "DemoRuntime.cs"


def fail(message: str) -> None:
    print(f"FAIL: {message}")
    sys.exit(1)


script_source = SCRIPT_PATH.read_text(encoding="utf-8-sig")
words_match = re.search(r"\bWords\s*=\s*\{(.*?)\}\s*;", script_source, re.S)
if words_match is None:
    fail(f"could not find Words initializer in {SCRIPT_PATH}")

words_body = re.sub(r"//[^\n]*", "", words_match.group(1))
words = [int(value, 16) for value in re.findall(r"0x([0-9A-Fa-f]+)", words_body)]
if not words or words[-1] != 0xFFFF or (len(words) - 1) % 6 != 0:
    fail("script words do not end with a six-word-pass-aligned 0xFFFF sentinel")

passes = (len(words) - 1) // 6
if words[1] != 0x081B:
    fail(f"first W1 target changed: expected 017E:081B, got 017E:{words[1]:04X}")

scene_source = SCENE_PATH.read_text(encoding="utf-8-sig")
dispatch_start = "public void DispatchSceneHandler(ushort w1)"
if dispatch_start not in scene_source or "public void DispatchW4Handler(ushort w4) => DispatchSceneHandler(w4);" not in scene_source:
    fail("W1/W4 handlers no longer share DispatchSceneHandler")

dispatch = scene_source.split(dispatch_start, 1)[1].split("default:", 1)[0]
dispatch = re.sub(r"//[^\n]*", "", dispatch)
cases = {int(value, 16) for value in re.findall(r"\bcase\s+0x([0-9A-Fa-f]+)", dispatch)}

missing = {
    (slot, words[pass_index * 6 + slot])
    for pass_index in range(passes)
    for slot in (1, 4)
    if words[pass_index * 6 + slot] not in cases
}
if missing:
    details = ", ".join(
        f"W{slot}@pass {pass_index}:017E:{target:04X}"
        for slot, target in sorted(missing)
        for pass_index in range(passes)
        if words[pass_index * 6 + slot] == target
    )
    fail(f"stored script target(s) fall through to the dispatch seam: {details}")

bootstrap_start = scene_source.split("// The managed runtime starts at the 017E:0749 main loop", 1)
if len(bootstrap_start) != 2:
    fail("could not find the verified post-bootstrap scene-global seed block")
bootstrap = bootstrap_start[1].split("// T1 script-stream image seed", 1)[0]
expected_words = {
    0x5FFF: 0x00ED,
    0x6001: 0x00AB,
    0x6005: 0x013F,
    0x6009: 0x00C7,
    0x6011: 0x3DAC,
}
for offset, value in expected_words.items():
    assignment = rf"Ds\.W\(\s*0x{offset:04X}\s*,\s*0x{value:04X}\s*\)\s*;"
    if re.search(assignment, bootstrap, re.I) is None:
        fail(f"post-bootstrap seed DS:{offset:04X}={value:04X} is missing")
if re.search(r"Ds\.B\(\s*0x600F\s*,\s*0xFF\s*\)\s*;", bootstrap, re.I) is None:
    fail("post-bootstrap seed DS:600F=FF is missing")

main_loop_source = MAIN_LOOP_PATH.read_text(encoding="utf-8-sig")
runtime_source = DEMO_RUNTIME_PATH.read_text(encoding="utf-8-sig")
if "Loop.RequestWalkYield();" not in runtime_source:
    fail("browser clock waits no longer request safe MainLoop yields")
if "_walkYieldRequested = true;" not in main_loop_source:
    fail("MainLoop no longer records deferred browser yields")

for phase, next_phase, dispatch, phase_update in (
    ("TearDown", "W2Gate", "SceneHandlerHook?.Invoke(w1)", "_walkPhase = WalkPhase.W2Gate"),
    ("W3Group", "W5Gate", "DispatchHandlerHook?.Invoke(w4)", "_walkPhase = WalkPhase.PassStart"),
):
    marker = f"case WalkPhase.{phase}:"
    next_marker = f"case WalkPhase.{next_phase}:"
    if marker not in main_loop_source or next_marker not in main_loop_source:
        fail(f"could not find the {phase} yield-deferral block")
    block = main_loop_source.split(marker, 1)[1].split(next_marker, 1)[0]
    ordered_tokens = (
        "_walkYieldDeferralDepth++",
        dispatch,
        phase_update,
        "_walkYieldDeferralDepth--",
        "YieldIfRequested();",
    )
    positions = [block.find(token) for token in ordered_tokens]
    if any(position < 0 for position in positions) or positions != sorted(positions):
        fail(f"{phase} no longer defers browser yields until dispatch state is saved")

# Regression: 017E:7BA1 loads the cursor score into AX (mov AX,word ptr DS:[53E2],
# oracle-verified A1E253) and that exact AX — not a residual value — feeds the glyph
# mapping call at 7BA9. Before this fix the residual Ax made 76FB treat the score as
# a resource id, so the WASM side requested frm1.sqz (ids 0x10..0x12, never opened by
# the target) and froze at t~103.7 s. Keep the load before the 0xFFFF guard.
driver_seams_source = (RUNTIME / "DriverSeams.cs").read_text(encoding="utf-8-sig")
load_pos = driver_seams_source.find("Ax = Ds.W(0x53E2);")
guard_pos = driver_seams_source.find("if (Ax == 0xFFFF) return;")
call_pos = driver_seams_source.find("CursorScoreUpdate76FB();")
if load_pos < 0 or guard_pos < 0 or call_pos < 0 or not (load_pos < guard_pos < call_pos):
    fail(
        "017E:7BA1 frm regression: RefreshSceneContent7B9E must load Ax = Ds.W(0x53E2) "
        "before the Ax==0xFFFF guard and CursorScoreUpdate76FB() (residual-Ax bug requests frm1.sqz)"
    )

unique_w1 = {words[index * 6 + 1] for index in range(passes)}
unique_w4 = {words[index * 6 + 4] for index in range(passes)}
print(
    f"OK: {passes} script passes, {len(unique_w1)} W1 targets, "
    f"{len(unique_w4)} W4 targets; dispatch, bootstrap, deferred-yield, and 7BA1 frm checks verified"
)
