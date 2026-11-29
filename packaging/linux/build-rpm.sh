#!/bin/sh
##############################################################################
# Builds the openkh-mods-manager RPM (Avalonia app + openkh-mods + Panacea).
#   packaging/linux/build-rpm.sh                         downloads Panacea from the
#                                                        release in panacea-release.txt
#   packaging/linux/build-rpm.sh --panacea-from <dir>    takes OpenKH.Panacea.dll and its
#                                                        dependencies from <dir>
# Output: target/rpm/RPMS/x86_64/openkh-mods-manager-*.rpm
##############################################################################
set -e

ROOT="$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)"
HERE="$ROOT/packaging/linux"
TOP="$ROOT/target/rpm"
STAGE="$TOP/stage/openkh-mods-manager"
PANACEA_FROM=""
[ "$1" = "--panacea-from" ] && PANACEA_FROM="$2"

DLLS="OpenKH.Panacea.dll avcodec-vgmstream-59.dll avformat-vgmstream-59.dll avutil-vgmstream-57.dll bass.dll
bass_vgmstream.dll libatrac9.dll libcelt-0061.dll libcelt-0110.dll libg719_decode.dll libmpg123-0.dll
libspeex-1.dll libvorbis.dll swresample-vgmstream-4.dll"

VERSION="$(grep -o '<AssemblyVersion>[^<]*' "$ROOT/OpenKh.Tools.ModsManager/OpenKh.Tools.ModsManager.csproj" | cut -d'>' -f2 | sed 's/\.0$//')"
RELEASE="1.git$(git -C "$ROOT" rev-parse --short HEAD)"

rm -rf "$TOP"
mkdir -p "$STAGE" "$TOP/SOURCES"

for project in OpenKh.Tools.ModsManager.Avalonia OpenKh.Command.ModsManager; do
    DOTNET_ROLL_FORWARD=Major dotnet publish "$ROOT/$project" -c Release \
        -o "$STAGE" -p:DebugType=None -p:DebugSymbols=false --nologo -v q
done
# Only Linux x64 native libraries are used by the package; the others (and debug symbols) are dropped.
find "$STAGE/runtimes" -mindepth 1 -maxdepth 1 ! -name linux-x64 -exec rm -rf {} +
find "$STAGE" -name '*.pdb' -delete

if [ -z "$PANACEA_FROM" ]; then
    TAG="$(cat "$HERE/panacea-release.txt")"
    PANACEA_FROM="$TOP/panacea"
    mkdir -p "$PANACEA_FROM"
    curl -sSL -o "$TOP/openkh.zip" "https://github.com/OpenKH/OpenKh/releases/download/$TAG/openkh.zip"
    for dll in $DLLS; do
        unzip -q -j -o "$TOP/openkh.zip" "openkh/Apps/$dll" -d "$PANACEA_FROM"
    done
    rm "$TOP/openkh.zip"
fi
for dll in $DLLS; do
    cp "$PANACEA_FROM/$dll" "$STAGE/"
done
cp "$ROOT/LICENSE" "$ROOT/NOTICE" "$STAGE/"

tar -cf "$TOP/SOURCES/openkh-mods-manager.tar" -C "$TOP/stage" openkh-mods-manager
cp "$HERE/openkh-mods-manager.desktop" "$HERE/openkh-mods-manager.png" "$TOP/SOURCES/"
rpmbuild -bb --quiet --define "_topdir $TOP" --define "pkg_version $VERSION" --define "pkg_release $RELEASE" \
    "$HERE/openkh-mods-manager.spec"

ls -l "$TOP"/RPMS/x86_64/*.rpm
