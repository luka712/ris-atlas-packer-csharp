#!/usr/bin/env bash
# Download prebuilt ris-atlas-packer native libraries from GitHub releases and
# place them under RisAtlasPacker/runtimes/<rid>/native.
#
# Usage:
#   scripts/fetch-native-binaries.sh              # latest release
#   scripts/fetch-native-binaries.sh v0.1.0       # specific tag
#   scripts/fetch-native-binaries.sh v0.1.0-dev.3 # develop pre-release
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
REPO="luka712/ris-atlas-packer-cpp"
TAG="${1:-}"
DEST="$ROOT/RisAtlasPacker/runtimes"

if ! command -v gh >/dev/null 2>&1; then
  echo "gh is required to download GitHub release assets." >&2
  exit 1
fi

if [[ -z "$TAG" ]]; then
  TAG="$(gh release view --repo "$REPO" --json tagName -q .tagName)"
fi

WORKDIR="$(mktemp -d)"
trap 'rm -rf "$WORKDIR"' EXIT

echo "Downloading $REPO $TAG"
gh release download "$TAG" --repo "$REPO" --dir "$WORKDIR" --pattern 'ris_atlas_packer-v*'

copy_lib() {
  local rid="$1"
  local libname="$2"
  local archive
  archive="$(find "$WORKDIR" -name "ris_atlas_packer-*-${rid}.tar.gz" -o -name "ris_atlas_packer-*-${rid}.zip" | head -n1)"
  if [[ -z "$archive" ]]; then
    echo "No archive for $rid in $TAG" >&2
    return 1
  fi

  local extract="$WORKDIR/extract-$rid"
  mkdir -p "$extract"
  case "$archive" in
    *.zip) unzip -q "$archive" -d "$extract" ;;
    *.tar.gz) tar -xzf "$archive" -C "$extract" ;;
  esac

  local found
  found="$(find "$extract" -type f -name "$libname" | head -n1)"
  if [[ -z "$found" ]]; then
    # Linux/macOS installs may use a versioned SONAME; take the real file.
    found="$(find "$extract" -type f -name "${libname}*" | head -n1)"
  fi
  if [[ -z "$found" ]]; then
    echo "Could not find $libname in $archive" >&2
    return 1
  fi

  mkdir -p "$DEST/$rid/native"
  cp "$found" "$DEST/$rid/native/$libname"
  echo "Installed $rid -> $DEST/$rid/native/$libname"
}

copy_lib linux-x64 libris_atlas_packer.so
copy_lib linux-arm64 libris_atlas_packer.so
copy_lib win-x64 ris_atlas_packer.dll
copy_lib win-arm64 ris_atlas_packer.dll
copy_lib osx-arm64 libris_atlas_packer.dylib
