**Native Linux version of the OpenKH Mods Manager.** Unofficial fork, not affiliated with or supported by the OpenKH
team; report problems at https://github.com/JoaoVitorSCS1999/OpenKh-Linux/issues. OpenKH is the work of Luciano
Ciccariello (Xeeynamo) and the OpenKH contributors (https://github.com/OpenKH/OpenKh); all credit for it goes to them.
Free to use under OpenKH's Apache 2.0 license.

**New in this version: themes and a new layout**
- Gruvbox themes: **Gruvbox Dark** (default), **Gruvbox Dark Hard** and **Gruvbox Light**, plus the classic Light and
  Dark and **Follow system** (Gruvbox Light on a light desktop, Gruvbox Dark on a dark one). Settings → Theme; the
  change is immediate.
- New layout: a sidebar with Mods, Presets, Build log and Settings, the game and a **Play** button (its arrow has Build
  only, Build only (fast), Run only and Fast restore); mod search; switches to turn mods on and off; right-click a mod
  to move, open or delete it; a details panel you can widen.
- Interface size from 90 % to 150 % (Settings, or Ctrl + / Ctrl − / Ctrl 0 in any window); the window remembers its size.
- All keyboard shortcuts work as before.

Native Linux OpenKH Mods Manager (Avalonia) and `openkh-mods` (the same Mods Manager on the command line), for the
Kingdom Hearts PC games on Steam. No Wine needed for the Mods Manager; the games still run in Proton.

**Install**
- Fedora: `sudo dnf install ./openkh-mods-manager-*.rpm`
- Debian / Ubuntu: `sudo apt install ./openkh-mods-manager_*_amd64.deb`

Needs the .NET runtime 8, 9 or 10 (installed with the package from your distribution's repositories). Open
"OpenKH Mods Manager" from the application menu.

**First run**
- New users: the set-up wizard finds the games in Steam, installs Panacea and Lua Backend and extracts the game data.
- Coming from the Windows Mods Manager under Wine: `openkh-mods import --from <your OpenKH folder>` once, before
  opening the app; it reuses your mods and settings without copying them.
- Steam launch option: under Proton the game loads Panacea only with
  `WINEDLLOVERRIDES="version=n,b" %command%` in the game's Properties → General → Launch Options. The wizard and
  "Run" tell you when it is missing.

Data folder: `~/.local/share/openkh`. Panacea in the package: from OpenKH release `release2-1810`.
