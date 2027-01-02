# Spice86.Generated — CFG-generated overrides for DUNEDEM.EXE

Scaffolding folder produced by Spice86's reverse-engineering pass over
`dunedemo\DUNEDEM.EXE` (the no-EMS direct-EXE invocation; dump identity
`D6B6CFC5…` = SHA256 of the EXE + option text). The generated override
sources compile and run **clean**: a full census run completed ~4 demo
loops with zero FailAsUntested / exception output.

## Provenance of the Spice86 API

This project does **not** use the NuGet `Spice86` 16.1.0 package — the
generator that produced these sources comes from Spice86 **master**, whose
APIs (e.g. `GeneratedStackFrame`, `DefineFunctionWithoutInterpreterFallback`,
`HardwareInterruptFunction` overrides, `IOverrideSupplier.GenerateFunctionInformations`)
are newer than the published package. The csproj therefore uses:

```xml
<ProjectReference Include="..\..\..\Spice86-master\src\Spice86\Spice86.csproj" />
```

pointing at the owner's clean master clone at
`C:\Users\noalm\source\repos\Spice86-master` (kept in sync with origin/master).

## Build

```
dotnet build Spice86.Generated.csproj -c Release
```

## Run (no EMS/XMS)

```
.\bin\Release\net10.0\Spice86.Generated.exe ^
  -e C:\Users\noalm\source\repos\dunedemo\dunedemo\DUNEDEM.EXE ^
  -a "FRA VGA ADL" --Cycles 3000
```

Program.cs appends `--OverrideSupplierClassName
Spice86.Generated.CfgGeneratedOverrideSupplier, Spice86.Generated`,
`--UseCodeOverride true` and `--ExpectedChecksum 5ACF35EC…` automatically.

## After any dump_all

Spice86's `dump_all` re-scaffolds this whole folder and **overwrites the
csproj back to the NuGet package form**. Restore the ProjectReference with:

```
python -X utf8 wasm\tools\capture\sync_generated_project.py
```

(the script copies the fresh dump sources into GeneratedProject, rewrites the
csproj references block, and builds Release).
