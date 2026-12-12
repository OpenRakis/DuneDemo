@echo off
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
set EDPATH=%WATCOM%\EDDAT
set WIPFC=%WATCOM%\WIPFC
cd C:\C\SRC
if not exist C:\BLDOUT mkdir C:\BLDOUT
del C:\BLDOUT\REPLOG.TXT 2>nul
echo === FULL 21-obj set, NOPATH lib, x10 === > C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att1: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att1: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att2: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att2: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att3: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att3: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att4: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att4: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att5: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att5: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att6: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att6: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att7: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att7: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att8: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att8: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att9: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att9: FAIL>>C:\BLDOUT\REPLOG.TXT
del C:\BLDOUT\REP.EXE 2>nul
wlink system dos name C:\BLDOUT\REP.EXE file *.OBJ library clibs.lib option quiet >> C:\BLDOUT\REPLOG.TXT
if exist C:\BLDOUT\REP.EXE echo att10: OK>>C:\BLDOUT\REPLOG.TXT
if not exist C:\BLDOUT\REP.EXE echo att10: FAIL>>C:\BLDOUT\REPLOG.TXT
echo === end === >> C:\BLDOUT\REPLOG.TXT
