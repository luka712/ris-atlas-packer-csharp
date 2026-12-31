#!/usr/bin/env bash
# Build the native library from ris-atlas-packer-cpp when GitHub release
# binaries are not available yet. The 0.1.0 HEAD commit is WIP: nlohmann-json
# is not wired into CMake/vcpkg, and builder_create uses kMaxPageDimension
# without its namespace. This script applies those two local workarounds.
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
SRC="${1:-}"
BRANCH="${RIS_ATLAS_PACKER_CPP_BRANCH:-0.1.0}"
WORKDIR="$(mktemp -d)"
trap 'rm -rf "$WORKDIR"' EXIT

if [[ -z "$SRC" ]]; then
  git clone --branch "$BRANCH" --single-branch --depth 1 \
    https://github.com/luka712/ris-atlas-packer-cpp.git "$WORKDIR/src"
  SRC="$WORKDIR/src"
fi

if ! grep -q 'nlohmann/json.hpp' "$SRC/src/atlas_json.cpp"; then
  echo "Unexpected source tree: $SRC" >&2
  exit 1
fi

# WIP compile fix: qualify kMaxPageDimension in the C API translation unit.
sed -i 's/resolved.max_width > kMaxPageDimension/resolved.max_width > ris_atlas_packer_internal::kMaxPageDimension/' \
  "$SRC/src/ris_atlas_packer.cpp"
sed -i 's/resolved.max_height > kMaxPageDimension/resolved.max_height > ris_atlas_packer_internal::kMaxPageDimension/' \
  "$SRC/src/ris_atlas_packer.cpp"

if [[ ! -f /usr/include/nlohmann/json.hpp ]]; then
  echo "nlohmann-json headers are required (package nlohmann-json3-dev)." >&2
  exit 1
fi

cmake -B "$WORKDIR/build" -S "$SRC" \
  -DCMAKE_BUILD_TYPE=Release \
  -DCMAKE_CXX_COMPILER="${CXX:-g++}" \
  -DBUILD_SHARED_LIBS=ON \
  -DRIS_ATLAS_PACKER_BUILD_TESTS=OFF \
  -DRIS_ATLAS_PACKER_BUILD_CLI=OFF
cmake --build "$WORKDIR/build" --config Release -j"$(nproc)"

mkdir -p "$ROOT/RisAtlasPacker/runtimes/linux-x64/native"
# Copy the real shared object, not the SONAME symlink.
SO="$(find "$WORKDIR/build" -type f -name 'libris_atlas_packer.so*' | head -n1)"
cp "$SO" "$ROOT/RisAtlasPacker/runtimes/linux-x64/native/libris_atlas_packer.so"
echo "Wrote $ROOT/RisAtlasPacker/runtimes/linux-x64/native/libris_atlas_packer.so"
