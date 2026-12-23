<p align="center">
  <img src="./images/OpenKH.png">
</p>

> ## OpenKH-Linux: the native Linux version of the OpenKH Mods Manager (unofficial fork)
>
> **This is the native Linux version**: the Mods Manager runs directly on Linux, with no Wine. It is **not** the official
> OpenKH; it is a fork of [OpenKH/OpenKh](https://github.com/OpenKH/OpenKh) that adds a **native Linux Mods Manager** (an
> Avalonia app and the `openkh-mods` command line) with `.rpm`, `.deb` and Arch packages, so Linux players can install and build
> KH mods natively. Only the games themselves still run in Proton.
>
> **You are free to use it.** OpenKH is released under the Apache 2.0 license, which lets anyone copy, modify and share it;
> this fork keeps that license, the original copyright and the NOTICE terms, and marks its changes in the commit history.
> Install it from the [Releases page](https://github.com/JoaoVitorSCS1999/OpenKh-Linux/releases) (Fedora:
> `sudo dnf install ./openkh-mods-manager-*.rpm`, Debian / Ubuntu: `sudo apt install ./openkh-mods-manager_*_amd64.deb`,
> Arch Linux: `sudo pacman -U ./openkh-mods-manager-*-x86_64.pkg.tar.zst`).
>
> **Why a fork.** The Linux port was written with the help of AI tools. OpenKH's community voted not to accept
> AI-generated code, so the maintainers declined it upstream (PRs #1309, #1310, #1311). That is their decision to make and
> this fork respects it: none of its code will be proposed to OpenKH again. It exists only so Linux players have a native
> option **until OpenKH supports Linux officially**; when it does, use the official release.
>
> **Please report problems with the Linux version [here](https://github.com/JoaoVitorSCS1999/OpenKh-Linux/issues), not to
> the OpenKH team**, who do not maintain or support this fork.
>
> **Credits.** Everything else in this repository (the formats, the tools, the Mods Manager's design, the Patcher,
> Panacea and the documentation) is the work of OpenKH's creator, Luciano Ciccariello
> ([Xeeynamo](https://github.com/Xeeynamo)), and the
> [OpenKH contributors](https://github.com/OpenKH/OpenKh/graphs/contributors). All credit for OpenKH goes to them; please
> support the [official project](https://github.com/OpenKH/OpenKh) and its documentation at [openkh.dev](https://openkh.dev/).

Aims to centralize all the technical knowledge of the 'Kingdom Hearts' game series in one place, providing documentation, tools, code libraries, and the foundation for modding the commercial games.

[![Build Status](https://github.com/OpenKh/OpenKh/actions/workflows/dotnet.yml/badge.svg)](https://github.com/OpenKH/OpenKh/actions/workflows/dotnet.yml)

## Documentation

All the documentation is located in the `/docs` folder in its raw form. A more web-friendly version can be accessed at: [https://openkh.dev/](https://openkh.dev/)

## Downloads

New builds of OpenKH are automatically generated every time one of the contributors inspects and approves a new proposed feature or fix. Those builds are considered stable as they are built from the `master` branch. The version format used in the builds is `YEAR.MONTH.DAY.BUILDID`.

[![OpenKh](https://img.shields.io/badge/OpenKh-Download-blue.svg)](https://github.com/OpenKH/OpenKh/releases)

All the builds from `master` and from pull requestes are generated from [GitHub Actions](https://github.com/OpenKh/OpenKh/actions).

After extracting a release, open `OpenKh.Launcher.exe`. The launcher presents the Mod Manager as the recommended option for installing and playing mods, while editors, converters, and command-line utilities remain in a separate section of the interface for mod creators. Modding tools can be marked as favorites so they stay at the top of the list between launcher sessions. All applications and their dependencies are stored together under `Apps`, leaving the release root with a single visible executable entry point. The launcher checks for update availability in the background and displays an indicator when a new version exists. Nothing is downloaded or installed until the user selects the update action and confirms it. Updates are applied without opening the Mod Manager. The launcher can also create a Mod Manager desktop shortcut.

Existing installations are migrated to the organized layout when the updated launcher or an existing Mod Manager shortcut is opened. Mod Manager settings, presets, mod lists, and user content remain available while obsolete application files are removed from the release root. A hidden compatibility entry point remains in the release root so existing shortcuts continue to work after migration and future updates.

OpenKH tools require the installation of the [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0). All the UI tools are designed to work on Windows, while command line tools will work on any operating system.


<p align="center">
  <img src="./images/Runtime.jpg" width="540">
</p>

Note: All CLI and GUI programs **should** be cross-platform, though extensive testing primarily happens on Windows systems. As such, users may be required to run GUI programs under a WINE prefix for Linux, Mac, BSD, etc.

Note: Since `OpenKh Build 1446 (master)` (Sep 16, 2025 release) OpenKh has changed the framework from .NET 6.0 to .NET 8.0.

## OpenKH in depth

<p align="center">
  <img src="./images/diagram.png" width="720">
</p>

From an architectural point of view, the code is structured to abstract low-level implementation such as file parsers and infrastructural logic to high-level functionalties such as 3D rendering or tools. The projects are layered to be able to share as much as code possible, but isolated in order to avoid coupling.

From a community perspective, OpenKH will provide the best form of documentation, modding portal and fan-game support that is derived from it.

## Build from source code

The minimum requirement is [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Once the repository is downloaded, `build.ps1` or `build.sh` needs be executed. This is determined by the operating system in use. Alternatively, for those who prefer an IDE environment under Windows, you can always open the included solution file `OpenKh.sln` in Visual Studio and compile through the `Build` menu.

## Additional info

### Future plans

* Provide a fully fledged and user friendly modding toolchain.
* Centralize modding downloads with a review system.
* Provide a friendly environment for mod users and creators alike.
* Create a community site and forum where users can openly interact with and help one another with modifications using OpenKH tools and documentation.
* Create a custom game engine that is compatible with assets from the retail games.

### Contribution

There is a [guide](CONTRIBUTING.md) describing how to contact the team and contribute to the project.

### License

The entire content of the repository is protected by the Apache 2.0 license. Some of the key points of the license are:

* You **can** copy, modify, and distribute the software.
* You **can** use this software privately.
* You **can** use this software for commercial purposes.
* You **can** append to the "NOTICE" file, if said file exists in the main repository.
* You **cannot** hold any contributor to the repository liable for damages.
* You **cannot** change or otherwise modify any patent, trademark, and attribution notices from the source repository.
* You **must** indicate changes made to the code, if any.
* You **must** include the same NOTICE file in every distribution, if included within the original repository.
* You **must** include the license and copyright notice with each and every distribution and fork.
* Any modifications of this code base **ABSOLUTELY MUST** be distributed with the same license, Apache 2.0.
