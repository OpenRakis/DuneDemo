@echo off
rem Run the reconstructed demo under Spice86.
rem The demo needs its data files (.SQZ/.DAT/...) from dunedemo\ on the emulated C: drive.
rem NOTE: the initial program (-e) must live INSIDE the emulated C: drive folder (-c):
rem the loader rejects anything outside it ("Cannot start ...: outside of the C: drive folder").
rem dunedemo\DUNEDEM.EXE is byte-identical to build\DUNEDEM.EXE (SHA256 5ACF35EC...), so
rem pointing -e at the C:-folder copy loses nothing.
cd /d "%~dp0"
rem No-EMS config per owner directive: DUNE.BAT's "EMS 386" tokens are not used.
dotnet Spice86\Spice86.dll -e "%~dp0dunedemo\DUNEDEM.EXE" -a "FRA VGA ADL" -c "%~dp0dunedemo"