@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

rem ============================================================
rem  Build DUNEDEM.EXE from the annotated asm-re sources with NASM.
rem
rem  Usage:
rem    build.bat    assemble + link + verify
rem
rem  Sources are the files listed in asm-re\order.txt, assembled with
rem  "nasm -f bin" and concatenated IN ORDER into build\DUNEDEM.EXE.
rem  Each source file covers one contiguous, file-offset-aligned range
rem  (its "org" directive equals its first file offset), so concatenation
rem  reproduces build\unpacked.exe exactly.
rem
rem  Requires: nasm on PATH.
rem  Verifies the result byte-for-byte against build\unpacked.exe.
rem ============================================================

where nasm >nul 2>nul
if errorlevel 1 (
    echo error: nasm not found in PATH
    exit /b 1
)

if not exist "asm-re\order.txt" (
    echo error: asm-re\order.txt not found
    exit /b 1
)
if not exist build mkdir build
del /q build\part_*.bin 2>nul

rem --- assemble every source listed in order.txt, in order
set "FAIL="
set "PARTS="
set /a N=0
for /f "usebackq eol=# tokens=1 delims=" %%f in ("asm-re\order.txt") do (
    set /a N+=1
    if not exist "asm-re\%%f" (
        echo error: asm-re\%%f listed in order.txt is missing
        set "FAIL=1"
    ) else (
        nasm -f bin "asm-re\%%f" -o "build\part_!N!.bin"
        if errorlevel 1 (
            echo BUILD FAILED: nasm reported errors for asm-re\%%f
            set "FAIL=1"
        ) else (
            if defined PARTS (set "PARTS=!PARTS!+build\part_!N!.bin") else (set "PARTS=build\part_!N!.bin")
        )
    )
)
if defined FAIL (
    echo.
    echo BUILD FAILED
    exit /b 1
)

rem --- concatenate the parts in manifest order into build\DUNEDEM.EXE
copy /b !PARTS! build\DUNEDEM.EXE >nul

rem --- verify: byte-compare against the target image
fc /b build\DUNEDEM.EXE build\unpacked.exe >nul 2>&1
if errorlevel 1 (
    echo MISMATCH vs build\unpacked.exe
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