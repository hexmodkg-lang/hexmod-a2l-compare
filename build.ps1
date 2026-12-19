$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /define:DESKTOP /main:HexmodA2l.Desktop /out:HexmodA2lCompare.exe Desktop.cs Reader.cs A2lCompare.cs
if ($LASTEXITCODE) {throw 'Desktop build failed'}
