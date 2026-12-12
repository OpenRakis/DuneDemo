@echo off
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
set EDPATH=%WATCOM%\EDDAT
set WIPFC=%WATCOM%\WIPFC
cd C:\C\SRC
if not exist C:\BLDOUT mkdir C:\BLDOUT
echo === wlib usage === > C:\BLDOUT\LIBLOG.TXT
wlib >> C:\BLDOUT\LIBLOG.TXT 2>&1
echo === try build lib === >> C:\BLDOUT\LIBLOG.TXT
del C:\BLDOUT\ALL.LIB 2>nul
wlib -q -bt=dos C:\BLDOUT\ALL.LIB +MAIN.OBJ +GLOBALS.OBJ +STUBS.OBJ +CODE_0~1.OBJ >> C:\BLDOUT\LIBLOG.TXT 2>&1
if exist C:\BLDOUT\ALL.LIB echo LIB-3obj: OK>>C:\BLDOUT\LIBLOG.TXT
if not exist C:\BLDOUT\ALL.LIB echo LIB-3obj: FAIL>>C:\BLDOUT\LIBLOG.TXT
echo === link exe from lib === >> C:\BLDOUT\LIBLOG.TXT
del C:\BLDOUT\LIBEXE.EXE 2>nul
wlink system dos name C:\BLDOUT\LIBEXE.EXE file C:\BLDOUT\ALL.LIB library clibs.lib >> C:\BLDOUT\LIBLOG.TXT 2>&1
if exist C:\BLDOUT\LIBEXE.EXE echo LINKFROMLIB: OK>>C:\BLDOUT\LIBLOG.TXT
if not exist C:\BLDOUT\LIBEXE.EXE echo LINKFROMLIB: FAIL>>C:\BLDOUT\LIBLOG.TXT
