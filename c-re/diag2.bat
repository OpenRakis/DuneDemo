@echo off
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
set EDPATH=%WATCOM%\EDDAT
set WIPFC=%WATCOM%\WIPFC
cd C:\C\SRC
if not exist C:\BLDOUT mkdir C:\BLDOUT
del C:\BLDOUT\W1.TXT 2>nul
del C:\BLDOUT\W2.TXT 2>nul
del C:\BLDOUT\W3.TXT 2>nul
del C:\BLDOUT\W4.TXT 2>nul
del C:\BLDOUT\D1.EXE 2>nul
del C:\BLDOUT\D2.EXE 2>nul
del C:\BLDOUT\D3.EXE 2>nul
del C:\BLDOUT\D4.EXE 2>nul
echo === W1 full-set NOPATH no-quiet === > C:\BLDOUT\W1.TXT
wlink system dos name C:\BLDOUT\D1.EXE file *.OBJ library clibs.lib >> C:\BLDOUT\W1.TXT
if exist C:\BLDOUT\D1.EXE echo W1: OK>>C:\BLDOUT\W1.TXT
if not exist C:\BLDOUT\D1.EXE echo W1: FAIL>>C:\BLDOUT\W1.TXT
echo === W2 full-set FULLPATH-shortline no-quiet === > C:\BLDOUT\W2.TXT
wlink system dos name C:\BLDOUT\D2.EXE file *.OBJ library C:\TOOLS\WATCOM\LIB286\DOS\CLIBS.LIB >> C:\BLDOUT\W2.TXT
if exist C:\BLDOUT\D2.EXE echo W2: OK>>C:\BLDOUT\W2.TXT
if not exist C:\BLDOUT\D2.EXE echo W2: FAIL>>C:\BLDOUT\W2.TXT
echo === W3 funcs-only NOPATH no-quiet === > C:\BLDOUT\W3.TXT
wlink system dos name C:\BLDOUT\D3.EXE file MAIN.OBJ GLOBALS.OBJ STUBS.OBJ CODE_0~1.OBJ library clibs.lib >> C:\BLDOUT\W3.TXT
if exist C:\BLDOUT\D3.EXE echo W3: OK>>C:\BLDOUT\W3.TXT
if not exist C:\BLDOUT\D3.EXE echo W3: FAIL>>C:\BLDOUT\W3.TXT
echo === W4 zones-only NOPATH no-quiet === > C:\BLDOUT\W4.TXT
wlink system dos name C:\BLDOUT\D4.EXE file ZONE_0*.OBJ ZONE_1*.OBJ library clibs.lib >> C:\BLDOUT\W4.TXT
if exist C:\BLDOUT\D4.EXE echo W4: OK>>C:\BLDOUT\W4.TXT
if not exist C:\BLDOUT\D4.EXE echo W4: FAIL>>C:\BLDOUT\W4.TXT
