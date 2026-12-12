@echo off
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
cd C:\C\SRC
if not exist C:\BLDOUT mkdir C:\BLDOUT
del C:\BLDOUT\*.OUT 2>nul
del C:\C\SRC\*.OBJ 2>nul
wcc -zq -c main.c > C:\BLDOUT\MAIN.OUT
wcc -zq -c globals.c > C:\BLDOUT\GLOBALS.OUT
wcc -zq -c stubs.c > C:\BLDOUT\STUBS.OUT
wcc -zq -c code_017E_main.c > C:\BLDOUT\CODEMAIN.OUT
wcc -zq -c zone_00.c > C:\BLDOUT\ZONE00.OUT
wcc -zq -c unity.c > C:\BLDOUT\UNITYX.OUT