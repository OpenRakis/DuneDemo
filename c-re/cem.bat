@echo off
C:
set WATCOM=C:\TOOLS\WATCOM
set PATH=%WATCOM%\BINW;%PATH%
set INCLUDE=%WATCOM%\H
cd C:\C\SRC
echo === DOSBOX COPY TEST === > C:\BLDOUT\CEM.TXT
copy /b code_017E_main.c C:\BLDOUT\CEM_COPY.BIN >> C:\BLDOUT\CEM.TXT 2>&1
if exist C:\BLDOUT\CEM_COPY.BIN echo COPY_OK >> C:\BLDOUT\CEM.TXT
if not exist C:\BLDOUT\CEM_COPY.BIN echo COPY_FAIL >> C:\BLDOUT\CEM.TXT
echo === STANDALONE COMPILE code_017E_main.c === >> C:\BLDOUT\CEM.TXT
del code_017E_main.obj 2>nul
wcc -c code_017E_main.c >> C:\BLDOUT\CEM.TXT
if exist code_017E_main.obj echo SA_OBJ_OK >> C:\BLDOUT\CEM.TXT
if not exist code_017E_main.obj echo SA_OBJ_MISSING >> C:\BLDOUT\CEM.TXT
echo === DONE === >> C:\BLDOUT\CEM.TXT