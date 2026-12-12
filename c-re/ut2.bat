@echo off
echo RAN > C:\BLDOUT\UT_RAN.TXT
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
set EDPATH=%WATCOM%\EDDAT
set WIPFC=%WATCOM%\WIPFC
cd C:\C\SRC
if not exist C:\BLDOUT mkdir C:\BLDOUT
echo === compile unity.c === > C:\BLDOUT\UNITY.TXT
del C:\C\SRC\UNITY.OBJ
owcc -zq -c unity.c >> C:\BLDOUT\UNITY.TXT
if exist C:\C\SRC\UNITY.OBJ echo COMPILE: OK>>C:\BLDOUT\UNITY.TXT
if not exist C:\C\SRC\UNITY.OBJ echo COMPILE: FAIL>>C:\BLDOUT\UNITY.TXT
echo === link unity.obj (single obj + clibs) === >> C:\BLDOUT\UNITY.TXT
del C:\BLDOUT\UNITY.EXE
wlink system dos name C:\BLDOUT\UNITY.EXE file C:\C\SRC\UNITY.OBJ library clibs.lib >> C:\BLDOUT\UNITY.TXT
if exist C:\BLDOUT\UNITY.EXE echo LINK: OK>>C:\BLDOUT\UNITY.TXT
if not exist C:\BLDOUT\UNITY.EXE echo LINK: FAIL>>C:\BLDOUT\UNITY.TXT
