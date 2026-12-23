**Native Linux version of the OpenKH Mods Manager.** Unofficial fork, not affiliated with or supported by the OpenKH
team; report problems at https://github.com/JoaoVitorSCS1999/OpenKh-Linux/issues. OpenKH is the work of Luciano
Ciccariello (Xeeynamo) and the OpenKH contributors (https://github.com/OpenKH/OpenKh); all credit for it goes to them.
Free to use under OpenKH's Apache 2.0 license.

**New in this version: custom launcher support**
- Kingdom Hearts HD 1.5+2.5: the custom launcher with Melon Mix support (it replaces
  `KINGDOM HEARTS HD 1.5+2.5 ReMIX.exe`) is detected, and **Play** / `openkh-mods launch` tell it to open the chosen
  game directly instead of stopping at its menu. With the original launcher nothing changes.
- With that launcher, a leftover `quick_launch` line is removed from `panacea_settings.txt`.
- Packages are now numbered by release, so package managers offer this one as an update.

Native Linux OpenKH Mods Manager (Avalonia) and `openkh-mods` (the same Mods Manager on the command line), for the
Kingdom Hearts PC games on Steam. No Wine needed for the Mods Manager; the games still run in Proton.

**Install**
- Fedora: `sudo dnf install ./openkh-mods-manager-*.rpm`
- Debian / Ubuntu: `sudo apt install ./openkh-mods-manager_*_amd64.deb`
- Arch Linux: `sudo pacman -U ./openkh-mods-manager-*-x86_64.pkg.tar.zst`

Needs the .NET runtime 8 or newer (installed with the package from your distribution's repositories). Open
"OpenKH Mods Manager" from the application menu.

**First run**
- New users: the set-up wizard finds the games in Steam, installs Panacea and Lua Backend and extracts the game data.
- Coming from the Windows Mods Manager under Wine: `openkh-mods import --from <your OpenKH folder>` once, before
  opening the app; it reuses your mods and settings without copying them.
- Steam launch option: under Proton the game loads Panacea only with
  `WINEDLLOVERRIDES="version=n,b" %command%` in the game's Properties → General → Launch Options. The wizard and
  "Run" tell you when it is missing.

Data folder: `~/.local/share/openkh`. Panacea in the package: from OpenKH release `release2-1810`.
