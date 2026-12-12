@echo off
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
set EDPATH=%WATCOM%\EDDAT
set WIPFC=%WATCOM%\WIPFC
echo === TEST1: hello.c NO -zq === > C:\BLDOUT\HT.TXT
del C:\C\SCRATCH\HELLO.OBJ 2>nul
cd C:\C\SCRATCH
wcc -c hello.c >> C:\BLDOUT\HT.TXT
if exist C:\C\SCRATCH\HELLO.OBJ echo TEST1_OBJ_OK >> C:\BLDOUT\HT.TXT
if not exist C:\C\SCRATCH\HELLO.OBJ echo TEST1_OBJ_MISSING >> C:\BLDOUT\HT.TXT
echo === TEST2: unity.c NO -zq === >> C:\BLDOUT\HT.TXT
del C:\C\SRC\UNITY.OBJ 2>nul
cd C:\C\SRC
wcc -c unity.c >> C:\BLDOUT\HT.TXT
if exist C:\C\SRC\UNITY.OBJ echo TEST2_OBJ_OK >> C:\BLDOUT\HT.TXT
if not exist C:\C\SRC\UNITY.OBJ echo TEST2_OBJ_MISSING >> C:\BLDOUT\HT.TXT
echo === TEST3: hello.c WITH -zq === >> C:\BLDOUT\HT.TXT
del C:\C\SCRATCH\HELLO.OBJ 2>nul
wcc -zq -c hello.c >> C:\BLDOUT\HT.TXT
if exist C:\C\SCRATCH\HELLO.OBJ echo TEST3_OBJ_OK >> C:\BLDOUT\HT.TXT
if not exist C:\C\SCRATCH\HELLO.OBJ echo TEST3_OBJ_MISSING >> C:\BLDOUT\HT.TXT
echo === DONE === >> C:\BLDOUT\HT.TXT