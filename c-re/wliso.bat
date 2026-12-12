@echo off
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
set EDPATH=%WATCOM%\EDDAT
set WIPFC=%WATCOM%\WIPFC
cd C:\C\SRC
if not exist C:\BLDOUT mkdir C:\BLDOUT
del C:\BLDOUT\WL_T1.EXE 2>nul
del C:\BLDOUT\WL_T2.EXE 2>nul
del C:\BLDOUT\WL_T3.EXE 2>nul
echo === T1 funcs-only (MAIN GLOBALS STUBS CODE_0*) === > C:\BLDOUT\DIAG.TXT
wlink system dos name C:\BLDOUT\WL_T1.EXE file MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0*.OBJ library C:\TOOLS\WATCOM\LIB286\DOS\CLIBS.LIB >> C:\BLDOUT\DIAG.TXT
if exist C:\BLDOUT\WL_T1.EXE (echo T1: EXE OK>>C:\BLDOUT\DIAG.TXT) else (echo T1: NO EXE>>C:\BLDOUT\DIAG.TXT)
echo === T2 all objs wildcard === >> C:\BLDOUT\DIAG.TXT
wlink system dos name C:\BLDOUT\WL_T2.EXE file *.OBJ library C:\TOOLS\WATCOM\LIB286\DOS\CLIBS.LIB >> C:\BLDOUT\DIAG.TXT
if exist C:\BLDOUT\WL_T2.EXE (echo T2: EXE OK>>C:\BLDOUT\DIAG.TXT) else (echo T2: NO EXE>>C:\BLDOUT\DIAG.TXT)
echo === T3 zones+funcs, no option quiet, stdout only === >> C:\BLDOUT\DIAG.TXT
wlink system dos name C:\BLDOUT\WL_T3.EXE file ZONE_0*.OBJ ZONE_1*.OBJ MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0*.OBJ library C:\TOOLS\WATCOM\LIB286\DOS\CLIBS.LIB option quiet >> C:\BLDOUT\DIAG.TXT
if exist C:\BLDOUT\WL_T3.EXE (echo T3: EXE OK>>C:\BLDOUT\DIAG.TXT) else (echo T3: NO EXE>>C:\BLDOUT\DIAG.TXT)
echo === done === >> C:\BLDOUT\DIAG.TXT