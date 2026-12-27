$ErrorActionPreference = 'Stop'
try {
    & (Join-Path $PSScriptRoot 'TacticalPauseLauncher.ps1')
} catch {
    Add-Type -AssemblyName System.Windows.Forms
    [System.Windows.Forms.MessageBox]::Show(
        "The launcher could not start.`r`n`r`n$($_.Exception.Message)",
        'Tactical Pause - startup error',
        [System.Windows.Forms.MessageBoxButtons]::OK,
        [System.Windows.Forms.MessageBoxIcon]::Error
    ) | Out-Null
}
