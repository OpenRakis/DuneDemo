@echo off
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
set EDPATH=%WATCOM%\EDDAT
set WIPFC=%WATCOM%\WIPFC
cd C:\C\SRC
if not exist C:\BLDOUT mkdir C:\BLDOUT
echo === subset link test (NOPATH, no-quiet) === > C:\BLDOUT\SUB.TXT
echo --- T1 : MAIN.OBJ --- >> C:\BLDOUT\SUB.TXT
del C:\BLDOUT\SUB_T1.EXE 2>nul
wlink system dos name C:\BLDOUT\SUB_T1.EXE file MAIN.OBJ library clibs.lib >> C:\BLDOUT\SUB.TXT
if exist C:\BLDOUT\SUB_T1.EXE echo T1: OK>>C:\BLDOUT\SUB.TXT
if not exist C:\BLDOUT\SUB_T1.EXE echo T1: FAIL>>C:\BLDOUT\SUB.TXT
echo --- T2 : MAIN.OBJ GLOBALS.OBJ --- >> C:\BLDOUT\SUB.TXT
del C:\BLDOUT\SUB_T2.EXE 2>nul
wlink system dos name C:\BLDOUT\SUB_T2.EXE file MAIN.OBJ GLOBALS.OBJ library clibs.lib >> C:\BLDOUT\SUB.TXT
if exist C:\BLDOUT\SUB_T2.EXE echo T2: OK>>C:\BLDOUT\SUB.TXT
if not exist C:\BLDOUT\SUB_T2.EXE echo T2: FAIL>>C:\BLDOUT\SUB.TXT
echo --- T3 : MAIN.OBJ GLOBALS.OBJ STUBS.OBJ --- >> C:\BLDOUT\SUB.TXT
del C:\BLDOUT\SUB_T3.EXE 2>nul
wlink system dos name C:\BLDOUT\SUB_T3.EXE file MAIN.OBJ GLOBALS.OBJ STUBS.OBJ library clibs.lib >> C:\BLDOUT\SUB.TXT
if exist C:\BLDOUT\SUB_T3.EXE echo T3: OK>>C:\BLDOUT\SUB.TXT
if not exist C:\BLDOUT\SUB_T3.EXE echo T3: FAIL>>C:\BLDOUT\SUB.TXT
echo --- T4 : MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0~1.OBJ --- >> C:\BLDOUT\SUB.TXT
del C:\BLDOUT\SUB_T4.EXE 2>nul
wlink system dos name C:\BLDOUT\SUB_T4.EXE file MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0~1.OBJ library clibs.lib >> C:\BLDOUT\SUB.TXT
if exist C:\BLDOUT\SUB_T4.EXE echo T4: OK>>C:\BLDOUT\SUB.TXT
if not exist C:\BLDOUT\SUB_T4.EXE echo T4: FAIL>>C:\BLDOUT\SUB.TXT
echo --- T5 : MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0~1.OBJ ZONE_00.OBJ --- >> C:\BLDOUT\SUB.TXT
del C:\BLDOUT\SUB_T5.EXE 2>nul
wlink system dos name C:\BLDOUT\SUB_T5.EXE file MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0~1.OBJ ZONE_00.OBJ library clibs.lib >> C:\BLDOUT\SUB.TXT
if exist C:\BLDOUT\SUB_T5.EXE echo T5: OK>>C:\BLDOUT\SUB.TXT
if not exist C:\BLDOUT\SUB_T5.EXE echo T5: FAIL>>C:\BLDOUT\SUB.TXT
echo --- T6 : MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0~1.OBJ ZONE_00.OBJ ZONE_01.OBJ --- >> C:\BLDOUT\SUB.TXT
del C:\BLDOUT\SUB_T6.EXE 2>nul
wlink system dos name C:\BLDOUT\SUB_T6.EXE file MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0~1.OBJ ZONE_00.OBJ ZONE_01.OBJ library clibs.lib >> C:\BLDOUT\SUB.TXT
if exist C:\BLDOUT\SUB_T6.EXE echo T6: OK>>C:\BLDOUT\SUB.TXT
if not exist C:\BLDOUT\SUB_T6.EXE echo T6: FAIL>>C:\BLDOUT\SUB.TXT
echo --- T7 : *.OBJ --- >> C:\BLDOUT\SUB.TXT
del C:\BLDOUT\SUB_T7.EXE 2>nul
wlink system dos name C:\BLDOUT\SUB_T7.EXE file *.OBJ library clibs.lib >> C:\BLDOUT\SUB.TXT
if exist C:\BLDOUT\SUB_T7.EXE echo T7: OK>>C:\BLDOUT\SUB.TXT
if not exist C:\BLDOUT\SUB_T7.EXE echo T7: FAIL>>C:\BLDOUT\SUB.TXT
echo === done === >> C:\BLDOUT\SUB.TXT
