@echo off
rem Run the reconstructed demo under Spice86.
rem The demo needs its data files (.SQZ/.DAT/...) from dunedemo\ on the emulated C: drive.
cd /d "%~dp0"
dotnet Spice86\Spice86.dll -e "%~dp0build\DUNEDEM.EXE" -a "FRA VGA ADL EMS 386" -c "%~dp0dunedemo"