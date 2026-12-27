# Locate existing installations without scanning entire disks.
function Get-CmdPauseSteamLibraries([string]$SteamRoot) {
    if ([string]::IsNullOrWhiteSpace($SteamRoot)) { return }
    $SteamRoot
    $config = Join-Path $SteamRoot 'steamapps\libraryfolders.vdf'
    if (Test-Path -LiteralPath $config -PathType Leaf) {
        try {
            $text = [IO.File]::ReadAllText($config)
            foreach ($match in [regex]::Matches($text, '"(?:path|\d+)"\s+"([^"\r\n]+)"')) {
                $path = $match.Groups[1].Value.Replace('\\', '\')
                if ([IO.Path]::IsPathRooted($path)) { $path }
            }
        } catch { }
    }
}

function Find-GameFolder {
    $candidates = [Collections.Generic.List[string]]::new()
    $steamRoots = [Collections.Generic.List[string]]::new()
    # Store registrations support custom installation directories.
    foreach ($base in @('HKCU:\SOFTWARE\GOG.com\Games','HKLM:\SOFTWARE\GOG.com\Games','HKLM:\SOFTWARE\WOW6432Node\GOG.com\Games')) {
        foreach ($key in @(Get-ChildItem -LiteralPath $base -ErrorAction SilentlyContinue)) {
            $entry = Get-ItemProperty -LiteralPath $key.PSPath -ErrorAction SilentlyContinue
            foreach ($property in @('path','installationPath')) {
                if ($entry.$property) { $candidates.Add([string]$entry.$property) }
            }
        }
    }
    foreach ($base in @('HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall','HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall','HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall')) {
        foreach ($key in @(Get-ChildItem -LiteralPath $base -ErrorAction SilentlyContinue)) {
            $entry = Get-ItemProperty -LiteralPath $key.PSPath -ErrorAction SilentlyContinue
            if ($entry.DisplayName -match '^Stronghold(?: HD)?(?:\s|$)' -and $entry.InstallLocation) { $candidates.Add([string]$entry.InstallLocation) }
        }
    }
    foreach ($key in @('HKCU:\Software\Valve\Steam','HKLM:\SOFTWARE\Valve\Steam','HKLM:\SOFTWARE\WOW6432Node\Valve\Steam')) {
        $entry = Get-ItemProperty -LiteralPath $key -ErrorAction SilentlyContinue
        foreach ($property in @('SteamPath','InstallPath')) {
            if ($entry.$property) { $steamRoots.Add([string]$entry.$property) }
        }
    }
    $parents = [Collections.Generic.List[string]]::new()
    foreach ($root in @($env:ProgramFiles,${env:ProgramFiles(x86)})) {
        if ($root) {
            $steamRoots.Add((Join-Path $root 'Steam'))
            foreach ($suffix in @('GOG Galaxy\Games','GOG Games','Steam\steamapps\common','Firefly Studios','')) {
                $parents.Add((Join-Path $root $suffix))
            }
        }
    }
    foreach ($drive in [IO.DriveInfo]::GetDrives()) {
        if ($drive.DriveType -eq [IO.DriveType]::Fixed -and $drive.IsReady) {
            foreach ($suffix in @('GOG Games','Games','Games\GOG Galaxy\Games','GOG Galaxy\Games','SteamLibrary\steamapps\common','Steam\steamapps\common','Games\Steam\steamapps\common')) {
                $parents.Add((Join-Path $drive.RootDirectory.FullName $suffix))
            }
            foreach ($suffix in @('Steam','SteamLibrary','Games\Steam')) { $steamRoots.Add((Join-Path $drive.RootDirectory.FullName $suffix)) }
        }
    }
    foreach ($steamRoot in ($steamRoots | Select-Object -Unique)) {
        foreach ($library in @(Get-CmdPauseSteamLibraries $steamRoot)) {
            $common = Join-Path $library 'steamapps\common'
            $parents.Add($common)
            $manifest = Join-Path $library 'steamapps\appmanifest_40950.acf'
            if (Test-Path -LiteralPath $manifest -PathType Leaf) {
                try {
                    $match = [regex]::Match([IO.File]::ReadAllText($manifest), '"installdir"\s+"([^"\r\n]+)"')
                    if ($match.Success) { $candidates.Add((Join-Path $common $match.Groups[1].Value)) }
                } catch { }
            }
        }
    }
    foreach ($parent in ($parents | Select-Object -Unique)) {
        foreach ($name in @('Stronghold Crusader Extreme HD','Stronghold Stronghold HD','Stronghold Crusader Extreme','Stronghold Crusader')) {
            $candidates.Add((Join-Path $parent $name))
        }
    }
    foreach ($candidate in ($candidates | Select-Object -Unique)) {
        if (Test-GameFolder $candidate) { return $candidate }
    }
    return ''
}
