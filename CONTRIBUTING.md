# Contributing

Build on Windows with Windows PowerShell and .NET Framework 4.x.
Run `powershell -NoProfile -File .\support\Build.ps1` from the repository root.

The build produces the launcher and `support/Hotkeys.exe`. Run the launcher
against a legally obtained Stronghold HD installation. Use a backed-up save
when checking pause, orders, placement, reports and resume behavior.

Keep game files and personal hotkey profiles out of commits. When adding a
supported executable, document its code fingerprint and the original bytes at
each patch site. Preserve the license notices.

GitHub Actions builds a downloadable ZIP on each push and pull request. The
workflow does not sign executables. A future signing integration can sign the
two built executables before packaging them for a release.
