@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

rem ============================================================
rem  Build DUNEDEM.EXE from asm-re\zone_NN.asm with NASM.
rem
rem  Usage:
rem    build.bat          assemble + link + verify
rem    build.bat regen    regenerate asm-re\zone_NN.asm (python tools\nasmgen.py) first
rem
rem  Requires: nasm on PATH (and python for "regen").
rem  Verifies the result byte-for-byte against build\unpacked.exe.
rem ============================================================

where nasm >nul 2>nul
if errorlevel 1 (
    echo error: nasm not found in PATH
    exit /b 1
)

if /i "%~1"=="regen" (
    python tools\nasmgen.py
    if errorlevel 1 exit /b 1
)

if not exist "asm-re\zone_00.asm" (
    echo error: asm-re\zone_00.asm not found - run "build.bat regen" first
    exit /b 1
)
if not exist build mkdir build
del /q build\zone_*.bin 2>nul

rem --- assemble each zone (flat binary, fixed ORG inside each .asm)
set "FAIL="
for %%f in (asm-re\zone_*.asm) do (
    nasm -f bin "%%~f" -o "build\%%~nf.bin"
    if errorlevel 1 set "FAIL=1"
)
if defined FAIL (
    echo.
    echo BUILD FAILED: nasm reported errors above
    exit /b 1
)

rem --- concatenate zones in numeric order into build\DUNEDEM.EXE
set "PARTS="
for /f "delims=" %%f in ('dir /b /on build\zone_*.bin') do set "PARTS=!PARTS!+build\%%f"
copy /b !PARTS:~1! build\DUNEDEM.EXE >nul

rem --- verify: byte-compare against the target image
fc /b build\DUNEDEM.EXE build\unpacked.exe >nul 2>&1
if errorlevel 1 (
    echo MISMATCH vs build\unpacked.exe - run "python tools\build.py" for a byte diff
    exit /b 1
)

for /f "skip=1 delims=" %%h in ('certutil -hashfile build\DUNEDEM.EXE SHA256') do if not defined H_BUILT set "H_BUILT=%%h"
for /f "skip=1 delims=" %%h in ('certutil -hashfile build\unpacked.exe SHA256') do if not defined H_TARGET set "H_TARGET=%%h"
echo built  SHA256: !H_BUILT!
echo target SHA256: !H_TARGET!
if not "!H_BUILT!"=="!H_TARGET!" (
    echo HASH MISMATCH
    exit /b 1
)
echo BYTE-EXACT MATCH: build\DUNEDEM.EXE
exit /b 0