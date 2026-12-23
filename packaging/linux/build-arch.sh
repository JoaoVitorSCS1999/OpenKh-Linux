#!/bin/sh
##############################################################################
# Builds the openkh-mods-manager package (Avalonia app + openkh-mods + Panacea) for Arch Linux.
#   packaging/linux/build-arch.sh [--panacea-from <dir> | --staged <version>]
# --staged packs the folder stage.sh already made in target/stage (its last line is the version).
# Needs makepkg, which refuses to run as root. Output: target/arch/openkh-mods-manager-*-x86_64.pkg.tar.zst
##############################################################################
set -e

ROOT="$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)"
HERE="$ROOT/packaging/linux"
OUT="$ROOT/target/arch"

if [ "$1" = "--staged" ]; then
    OPENKH_VERSION="${2:?--staged needs the version stage.sh printed}"
else
    OPENKH_VERSION="$(sh "$HERE/stage.sh" "$@" | tail -1)"
fi
# pacman orders by this number; pkgrel allows digits only, so there is no commit hash here.
OPENKH_RELEASE="$(cat "$HERE/package-release.txt")"
export OPENKH_VERSION OPENKH_RELEASE

rm -rf "$OUT"
mkdir -p "$OUT"
tar -cf "$OUT/openkh-mods-manager.tar" -C "$ROOT/target/stage" openkh-mods-manager
cp "$HERE/PKGBUILD" "$HERE/openkh-mods-manager.desktop" "$HERE/openkh-mods-manager.png" "$OUT/"
# --nodeps: the dependencies are for running the app, not for packing it.
(cd "$OUT" && PKGDEST="$OUT" PKGEXT=.pkg.tar.zst makepkg --force --nodeps)
ls -l "$OUT"/*.pkg.tar.zst
