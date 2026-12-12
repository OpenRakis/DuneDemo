@echo off
rem Set the Open Watcom 2.0 DOS toolchain environment inside DOSBox.
rem OWSETENV.BAT hardcodes C:\WATCOM; we mount the repo root as C: so the
rem real path is C:\TOOLS\WATCOM.
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
set EDPATH=%WATCOM%\EDDAT
set WIPFC=%WATCOM%\WIPFC