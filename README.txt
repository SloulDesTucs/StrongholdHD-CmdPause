================================================================================
                    StrongholdHD - CmdPause - README
================================================================================
TABLE OF CONTENTS

 No. | Section
-----+-------------------------------------------------
 1 | FEATURES
 a |----- Tactical pause and command input
 b |----- Controls and hotkeys
 c |----- Game detection and launcher
 d |----- Other details
 2 | INSTALLATION INSTRUCTIONS
 3 | OVERVIEW & HOW TO USE
 a |----- Launcher and game selection
 b |----- Tactical pause, reports, and construction
 c |----- Controls and profiles
 d |----- Typing mode
 4 | COMPATIBILITY & TROUBLESHOOTING
 5 | CREDITS, RIGHTS & DISCLAIMER
 6 | Licenses


--------------------------------------------------------------------------------
1. FEATURES
--------------------------------------------------------------------------------
 a |----- Tactical pause and command input
- Pause and resume Stronghold HD.
- Issue supported keyboard, unit, interface, and placement commands while the
  simulation is paused.
- The pause patch leaves the game's main simulation pause gate intact.

 b |----- Controls and hotkeys
- Customize Stronghold HD keyboard shortcuts from the launcher.
- The default pause key is Space. The default Flatten landscape key is B.
- Search the list, click a keybind to edit it, or click its cross to clear it.
- Resolve conflicts by swapping a keybind or reassigning it.
- Reset selected restores one action; Restore defaults resets the profile.
- Save applies pending changes. Cancel discards edits since the last save.
- Ctrl+Alt+F12 temporarily suspends custom hotkeys for typing; press it again
  to restore them. This shortcut is fixed and reserved.
- Custom hotkeys act only while Stronghold HD is in the foreground.

 c |----- Game detection and launcher
- Search saved paths, GOG registrations, Windows installation records, Steam
  libraries (including other drives), and common game folders.
- Save & Play saves pending hotkey edits before starting Stronghold HD.
- Manually browse for the installation folder if automatic detection fails.
- The selected folder must contain Stronghold.exe.

 d |----- Other details
- Apply memory patches to the running game only. Installed game files are not
  modified.
- Check the executable's code fingerprint and expected instructions before
  applying a patch.
- The background hotkey helper exits when the game closes.
- No AutoHotkey installation is required.


--------------------------------------------------------------------------------
2. INSTALLATION INSTRUCTIONS
--------------------------------------------------------------------------------
Step 1: Extract the complete ZIP file into a folder you can keep. The launcher
        and this Readme should appear at the archive root, with a support folder.
Step 2: Close any running Stronghold HD game, or leave one instance open for the
        launcher to attach to.
Step 3: Open "StrongholdHD - CmdPause.exe".
Step 4: Allow the launcher to search for Stronghold.exe. If it does not find it,
        click "..." and select the folder containing Stronghold.exe.
Step 5: Customize hotkeys if desired, then click "Save & Play".

Keep the support folder beside the launcher. Hotkey profiles are stored under
%LOCALAPPDATA%StrongholdHDTacticalPause and remain separate from the ZIP.


--------------------------------------------------------------------------------
3. OVERVIEW & HOW TO USE
--------------------------------------------------------------------------------
StrongholdHD - CmdPause is a portable launcher and tactical-pause utility for
Stronghold HD. It pauses the game simulation while allowing supported commands
and interface actions.

A- LAUNCHER AND GAME SELECTION
------------------------------
- Automatic detection checks a previously saved valid path first, then GOG
  registrations, Windows installed-program records, Steam libraries, and common
  game folders on fixed drives. Steam libraries on other drives are included.
- If the game is not detected, click "..." and choose the directory containing
  Stronghold.exe.
- Click "Save & Play" to save pending hotkey edits and launch the game. The
  launcher applies its supported-build memory patch and starts the hotkey helper
  when that profile has custom bindings.
- If one matching Stronghold.exe is already running from the selected folder,
  the launcher attaches to it. It refuses multiple matching instances.
- Keep the support folder beside the launcher. The C# source and metadata are
  not required at runtime; retain the license when redistributing.

B- TACTICAL PAUSE, REPORTS, AND CONSTRUCTION
--------------------------------------------
- Press Space by default to pause or resume. The pause key can be changed in
  the hotkey list.
- While paused, issue supported keyboard commands, unit orders, and construction
  placement commands. The main simulation pause gate remains active.
- The patch bypasses pause checks in command input, interface dispatch, Reports,
  placement tools, and unit interaction.
- Mouse clicks and gestures are not remapped by the hotkey editor. The game's
  own mouse controls remain in use while paused.
- This package has passed code and patch checks, but behavior still needs live
  gameplay confirmation. Try it first in a disposable or backed-up game session.

C- CONTROLS AND PROFILES
------------------------
- Stronghold HD uses one hotkey profile. Search by action or keybind. Click the
  keybind cell to record a new shortcut; click the cross in Clear to remove it.
- If a key is already assigned, choose Swap to exchange the two bindings or
  Reassign to transfer the key and clear its previous assignment.
- "Reset selected" restores one action's default. "Restore defaults" resets the
  full profile.
- "Save" commits edits. "Cancel" discards edits made since the last save.
  Closing the launcher discards unsaved edits. "Save & Play" saves before launch.
- Default bindings: Space pauses, B flattens the landscape. B originally focused
  the Barracks, so Barracks focus is unbound in the defaults.
- Some game actions share a native shortcut. The editor remaps native keyboard
  shortcuts; it does not independently rebind every internal action. Mouse
  controls and modifier-only keys are not remapped.
- Profiles are saved in
  %LOCALAPPDATA%StrongholdHDTacticalPausehotkeys-standard.xml.
- The game-code fingerprint currently supports the inspected Stronghold HD
  executable. Other builds are rejected unless their code matches.

D- TYPING MODE
--------------
- Press Ctrl+Alt+F12 while the game is focused to suspend custom hotkeys for
  typing in chat or text fields. Press it again to restore custom hotkeys.
- The shortcut is fixed, reserved, and cannot be customized. The tray icon also
  provides "Toggle typing mode" and "Stop custom hotkeys".
- Typing mode does not activate automatically in text fields. Custom hotkeys
  operate only while the launched game has focus.


--------------------------------------------------------------------------------
4. COMPATIBILITY & TROUBLESHOOTING
--------------------------------------------------------------------------------
Requirements:
- Windows with Windows PowerShell 5.1 and .NET Framework 4.x.
- A Stronghold HD installation containing Stronghold.exe.
- Extract the full archive and keep the support folder beside the launcher.

Notes:
- The launcher checks the executable's .text fingerprint and expected code
  before patching. It refuses unrecognized executables. Other builds may not
  work even if automatic detection finds their installation.
- The game files are not permanently modified. Patches apply to the running
  process and disappear when the game closes.
- The patch has passed static instruction checks and branch emulation. It still
  needs live gameplay confirmation.
- Multiplayer use is unsupported.
- If the game runs as administrator, run the launcher at the same privilege level.
- If custom hotkeys stop responding, check typing mode and game focus. Close and
  relaunch the game through the mod after saving new bindings.
- If the launcher rejects a build, report the displayed code SHA-256. Do not
  bypass its code checks.
- If automatic detection fails, use "..." to select the folder containing
  Stronghold.exe. Unregistered portable installations may require manual browsing.

Removal:
Close the game and launcher, then delete the extracted StrongholdHD - CmdPause
folder. User hotkey profiles under %LOCALAPPDATA%StrongholdHDTacticalPause
are separate and can be removed separately if you no longer need them.


--------------------------------------------------------------------------------
5. CREDITS, RIGHTS & DISCLAIMER
--------------------------------------------------------------------------------
Mod author: Sloul Des Tucs

CREDITS
- OpenAI Codex: development assistance.
- Stronghold HD's bundled keyboard reference.

Stronghold is a trademark or property of its respective rights holders. This
unofficial fan-made utility is not affiliated with or endorsed by Firefly
Studios. The package contains no game assets and requires a legally obtained
game copy.

This modification is provided "AS IS", without warranty of any kind. Use it at
your own risk. The author is not responsible for lost data, damaged files, or
other issues resulting from use. Keep backups of custom hotkey profiles.


--------------------------------------------------------------------------------
6. Licenses
--------------------------------------------------------------------------------
The launcher code is licensed under the MIT License in "supportLICENSE.txt".
Stronghold remains the property of its respective rights holders.
