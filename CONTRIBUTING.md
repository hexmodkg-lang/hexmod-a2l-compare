# Contributing

Run the build and Python tests from [README](README.md). For desktop changes, also run ./build.ps1 on Windows and check both demo files. Run HexmodA2lCompare.exe --self-test from the project root to verify filtering and export with synthetic data. Keep CLI output deterministic across operating systems.

## Reporting an issue

Include your OS, version or commit, command or button sequence, expected and actual output. Reduce the input to a fictional MODULE and CHARACTERISTIC. Never attach customer files, VINs, firmware, proprietary definitions or private paths. Polish and English reports are welcome.

## Next priorities

- Add line numbers to parser diagnostics. A malformed block should identify the failing line.
- Measure peak memory on synthetic large definitions before raising limits.

For a pull request, include a regression test and explain any change to report fields. Contributions must be compatible with GPL-3.0-or-later.
