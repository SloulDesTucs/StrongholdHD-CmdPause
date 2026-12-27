# Building from source

On Windows with Windows PowerShell 5.1 and .NET Framework 4.x, run:

```powershell
powershell.exe -NoProfile -File .\support\Build.ps1
```

The build creates the launcher at the repository root and Hotkeys.exe in support.
Keep the support directory beside the launcher. GitHub Actions builds and packages
both executables without needing a copy of the game. Gameplay testing requires a
legally obtained supported Stronghold HD installation.

## Future code signing

The Windows build workflow produces an unsigned artifact from repository source.
Before applying to SignPath Foundation, verify the public repository, successful
builds, ownership and current eligibility requirements. Configure the signing
policy and integration only after approval. Both executable files should be
covered by the signing policy; the final package should contain signed outputs.
No signing credentials are included and no signing service is configured.
