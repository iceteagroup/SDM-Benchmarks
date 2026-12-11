#!/usr/bin/env bash
# Downloads the Impeller standalone SDK (Flutter's prebuilt impeller_sdk.zip: libimpeller, impeller.h, licences) for
# this machine into bench/lib/impeller/<rid>/, where the impeller runner looks for it. The zip is published by
# Flutter's CI for every engine commit:
#   https://storage.googleapis.com/flutter_infra_release/flutter/<engine sha>/<platform>/impeller_sdk.zip
# Usage: tools/get-impeller.sh [engine sha]   (default: the pinned one below; "stable" = Flutter stable's engine today)
set -euo pipefail

# Flutter stable's engine (bin/internal/engine.version on the stable branch) when this was pinned, December 2026.
PINNED=95122026668d749d712dbdb069255e7385e5029f
SHA=${1:-$PINNED}
if [ "$SHA" = "stable" ]; then
  SHA=$(curl -fsSL https://raw.githubusercontent.com/flutter/flutter/stable/bin/internal/engine.version)
fi

case "$(uname -s)-$(uname -m)" in
  Linux-x86_64) PLATFORM=linux-x64 ;;
  Linux-aarch64|Linux-arm64) PLATFORM=linux-arm64 ;;
  *) echo "The impeller runner supports Linux x64 and ARM64 only (OpenGL ES through EGL)." >&2; exit 1 ;;
esac

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DEST="$ROOT/bench/lib/impeller/$PLATFORM"
if [ -f "$DEST/ENGINE_SHA" ] && [ "$(cat "$DEST/ENGINE_SHA")" = "$SHA" ] && [ -f "$DEST/lib/libimpeller.so" ]; then
  echo "Impeller SDK $SHA already in $DEST"
  exit 0
fi

TMP=$(mktemp -d)
trap 'rm -rf "$TMP"' EXIT
URL="https://storage.googleapis.com/flutter_infra_release/flutter/$SHA/$PLATFORM/impeller_sdk.zip"
echo "Downloading $URL"
curl -fSL --retry 3 -o "$TMP/impeller_sdk.zip" "$URL"
rm -rf "$DEST"
mkdir -p "$DEST"
unzip -q "$TMP/impeller_sdk.zip" -d "$DEST"
echo "$SHA" > "$DEST/ENGINE_SHA"
# The prebuilt library carries debug symbols (about 100 MB); strip them if strip exists.
command -v strip >/dev/null && strip --strip-debug "$DEST/lib/libimpeller.so" || true
echo "Impeller SDK $SHA ($PLATFORM) in $DEST"
