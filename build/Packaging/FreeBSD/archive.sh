#!/usr/bin/env bash
set -euo pipefail
umask 022

ROOT="$(cd "$(dirname "$0")/../../.." && pwd)"
VERSION="${1:?Usage: bash archive.sh <version> <output directory> <executable> [native directory]}"
OUTPUT="${2:?Usage: bash archive.sh <version> <output directory> <executable> [native directory]}"
EXECUTABLE="${3:?Usage: bash archive.sh <version> <output directory> <executable> [native directory]}"
NATIVE="${4:-$ROOT/external/LibreWPF/freebsd-x64}"
APPLICATION_ID="io.github.KloBraticc.Zerostrap"
RUNTIME_DEPENDENCIES="libX11 libXext libXrandr libXinerama libXcursor libXi libXcomposite libXdamage libxkbcommon fontconfig freetype2 vulkan-loader mesa-libs sqlite3 libarchive onnxruntime ffmpeg krb5"
PUBLISH="$(cd "$(dirname "$EXECUTABLE")" && pwd)"

[ -s "$EXECUTABLE" ] || { echo "The FreeBSD executable is missing"; exit 1; }
mkdir -p "$OUTPUT"
OUTPUT="$(cd "$OUTPUT" && pwd)"
FINAL_TARGET="$OUTPUT/Zerostrap_${VERSION}_freebsd-x64.tar.gz"
rm -f "$FINAL_TARGET"

STAGE="$(mktemp -d "${TMPDIR:-/tmp}/zerostrap-freebsd.XXXXXX")"
trap 'rm -rf "$STAGE"' EXIT
BUNDLE="$STAGE/Zerostrap"
mkdir -p "$BUNDLE/share/applications" "$BUNDLE/share/icons/hicolor/256x256/apps" "$BUNDLE/share/metainfo" "$BUNDLE/share/licenses/zerostrap"
cp "$EXECUTABLE" "$BUNDLE/Zerostrap"
chmod 755 "$BUNDLE/Zerostrap"
printf 'Install the FreeBSD runtime dependencies:\n\n  pkg install %s\n\nRun ./Zerostrap from this directory.\n' "$RUNTIME_DEPENDENCIES" > "$BUNDLE/README.txt"
cp "$ROOT/build/Packaging/Linux/zerostrap.desktop" "$BUNDLE/share/applications/$APPLICATION_ID.desktop"
cp "$ROOT/src/Zerostrap.App/Zerostrap.png" "$BUNDLE/share/icons/hicolor/256x256/apps/$APPLICATION_ID.png"
cp "$ROOT/build/Packaging/Linux/$APPLICATION_ID.metainfo.xml" "$BUNDLE/share/metainfo/$APPLICATION_ID.metainfo.xml"
cp "$ROOT/LICENSE" "$BUNDLE/share/licenses/zerostrap/LICENSE"
cp "$ROOT/THIRD-PARTY-NOTICES.txt" "$ROOT/legal/sources/Bibata-Cursor-v2.0.7.tar.gz" "$BUNDLE/share/licenses/zerostrap/"
[ ! -f "$NATIVE/GLFW-LICENSE.txt" ] || cp "$NATIVE/GLFW-LICENSE.txt" "$BUNDLE/share/licenses/zerostrap/GLFW-LICENSE.txt"
[ ! -d "$PUBLISH/licenses" ] || cp "$PUBLISH/licenses/"* "$BUNDLE/share/licenses/zerostrap/"
find "$BUNDLE" -type f ! -path "$BUNDLE/Zerostrap" -exec chmod 644 {} +
chmod -R go-w "$BUNDLE"

UNCOMPRESSED="$STAGE/Zerostrap_${VERSION}_freebsd-x64.tar"
if tar --version 2>/dev/null | grep -q 'GNU tar'; then
  tar --sort=name --mtime="@${SOURCE_DATE_EPOCH:-0}" --owner=0 --group=0 --numeric-owner --mode=u=rwX,go=rX --exclude="Zerostrap/Zerostrap" -C "$STAGE" -cf "$UNCOMPRESSED" Zerostrap
  tar --mtime="@${SOURCE_DATE_EPOCH:-0}" --owner=0 --group=0 --numeric-owner --mode=0755 -C "$STAGE" -rf "$UNCOMPRESSED" Zerostrap/Zerostrap
else
  tar --uid 0 --gid 0 --numeric-owner -C "$STAGE" -cf "$UNCOMPRESSED" Zerostrap
fi
if split -n 8 -a 1 "$UNCOMPRESSED" "$STAGE/part." 2>/dev/null; then
  pids=()
  for part in "$STAGE"/part.?; do
    gzip -n -1 "$part" &
    pids+=("$!")
  done
  for pid in "${pids[@]}"; do wait "$pid"; done
  cat "$STAGE"/part.?.gz > "$FINAL_TARGET"
else
  gzip -n -1 -c "$UNCOMPRESSED" > "$FINAL_TARGET"
fi
echo "Built $FINAL_TARGET"
echo "Runtime packages: pkg install $RUNTIME_DEPENDENCIES"
