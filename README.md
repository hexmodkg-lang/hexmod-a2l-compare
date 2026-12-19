# HEXMOD A2L Compare

[Polski](README.pl.md) · [Windows releases](https://github.com/hexmodkg-lang/hexmod-a2l-compare/releases) · [Contribute](CONTRIBUTING.md) · [Test runs](https://github.com/hexmodkg-lang/hexmod-a2l-compare/actions)

**Which calibration definitions moved between software versions?** Open two standalone A2L files to see added, removed and changed characteristics. All processing stays on your computer.

**[Download Windows beta](https://github.com/hexmodkg-lang/hexmod-a2l-compare/releases/download/v1.0.0-beta.2/HexmodA2lCompare.exe)** · [View all 8 differences](example.csv) · [Report a problem](https://github.com/hexmodkg-lang/hexmod-a2l-compare/issues/new?template=report.yml)

Unsigned executable · [SHA-256 checksum](https://github.com/hexmodkg-lang/hexmod-a2l-compare/releases/download/v1.0.0-beta.2/SHA256SUMS.txt)  
Use synthetic examples only. Issues are public.

![Polish desktop view showing eight differences in the synthetic sample](preview.png)

## Try the demo

1. On Windows, run HexmodA2lCompare.exe from Releases or build it with PowerShell using ./build.ps1. The desktop preview requires .NET Framework 4.5 or later. It is unsigned.
2. Select [demo-v1.a2l](demo-v1.a2l) as the base file. The first view lists all six entries.
3. Compare it with [demo-v2.a2l](demo-v2.a2l). Expect two additions, two removals and four changes. Export the table to a new HTML, CSV, JSON or TSV file.

| Characteristic | Before | After | Interpretation |
|---|---|---|---|
| BoostTarget | MAP @ 0x1400 | MAP @ 0x1500 | Address moved |
| VehicleSpeed | VALUE @ 0x2C00 | MAP @ 0x2C00 | Type changed at the same address |
| AirMass | — | MAP @ 0x1100 | Added |

The examples use invented addresses. A changed definition alone cannot tell you whether the calibration values changed.

## Find one change

After comparing the demo files, select **Changed** and type **vehicle** in **Module or map**. One of eight rows remains. VehicleSpeed changed from VALUE to MAP at the same address, 0x2C00.

Exports contain only visible rows. To restore all rows, empty the search box and select **All**. The **Clear** button also clears the file selection.

## Command line



With .NET 9 SDK and Python 3 for tests, run from this directory:

    dotnet build -c Release
    dotnet bin/Release/net9.0/A2lCompare.dll before.a2l after.a2l
    python test.py dotnet bin/Release/net9.0/A2lCompare.dll

On Windows with .NET Framework 4.x and its C# compiler, use PowerShell:

    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /out:A2lCompare.exe Reader.cs A2lCompare.cs
    .\A2lCompare.exe before.a2l after.a2l
    python test.py .\A2lCompare.exe

Use --format csv, --format json or --format html before the input paths to change the default TSV output. For example:

    dotnet bin/Release/net9.0/A2lCompare.dll --format html before.a2l after.a2l > report.html

Omit the second input for a full inventory. The synthetic example reports Torque in module ECU moving from 0x1000 to 0x1200. Two inputs produce only ADDED, REMOVED and CHANGED rows. Identical inventories produce just the header. Exit codes are 0 for successful inspection and 2 for input or usage errors.

## Scope

Matches case-sensitive MODULE and CHARACTERISTIC names. Reports the declared kind and unsigned 32-bit ECU address. A renamed item appears as removal and addition. Addresses are not binary offsets. The tool does not evaluate formulas, resolve layouts, check calibration values or establish firmware compatibility.

Use small standalone UTF-8 files (64 MiB maximum) with simple identifiers. External includes, nonzero address extensions, duplicate keys and unsupported names are rejected. This is a structural reader for a subset of A2L, not a full syntax validator. The examples demonstrate that subset only.

## Origin and contributions

Derived from the lexer and nested block reader of HEXMOD Oil Fix 0.12.4, source/A2l.cs (October 2026). This standalone command, comparison logic, examples and tests were added in December 2026. No historical public usage is claimed. Distributed under GPL-3.0-or-later. See LICENSE and Reader.cs.

Please include a minimal synthetic example, expected result and tool version with bug reports. Do not upload proprietary definitions, firmware, VINs or customer files. Run test.py before submitting changes.
