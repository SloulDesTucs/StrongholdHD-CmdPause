$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $compiler)) { throw '.NET Framework 4.x compiler was not found.' }
& $compiler /nologo /target:winexe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/out:$PSScriptRoot\Hotkeys.exe" "$PSScriptRoot\Hotkeys.cs"
if ($LASTEXITCODE -ne 0) { throw 'Hotkey compilation failed.' }
$destination = Join-Path (Split-Path $PSScriptRoot -Parent) 'StrongholdHD - CmdPause.exe'
& $compiler /nologo /target:winexe /reference:System.Windows.Forms.dll "/out:$destination" "$PSScriptRoot\StrongholdHD - CmdPause.cs"
if ($LASTEXITCODE -ne 0) { throw 'Launcher compilation failed.' }
Write-Output 'Built StrongholdHD - CmdPause successfully.'
