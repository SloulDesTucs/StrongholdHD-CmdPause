# Code signing policy

The current release is unsigned. GitHub Actions compiles the launcher and
hotkey helper from the checked-out source and publishes the ZIP from that
same run. The release tag records the source commit.

For a future SignPath Foundation application, use the public Windows build
as the trusted build and submit its artifact for origin verification.
Configure Authenticode signing for `StrongholdHD - CmdPause.exe` and
`support/Hotkeys.exe`, then publish the resulting signed package after
manual approval. Record the designated committers, reviewers, and signing
approvers before enabling signing.

The launcher searches local installation records and folders and stores
hotkey settings locally. It does not send telemetry.

[SignPath Foundation terms](https://signpath.org/terms)
