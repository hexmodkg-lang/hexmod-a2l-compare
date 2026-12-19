# HEXMOD A2L Compare

Inspect one standalone A2L definition or compare characteristic addresses and types across two versions. Outputs tab-separated text. Files stay local. No firmware or online service required.

## Try it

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

## Polski

Program wypisuje nazwy, typy i adresy map z jednego pliku A2L lub porównuje dwie wersje definicji. Wynik można zapisać do TSV. Zmiana adresu nie dowodzi zmiany wartości mapy. Przykłady zawierają wyłącznie dane syntetyczne.

