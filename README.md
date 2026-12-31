# RisAtlasPacker

C# bindings for the [ris-atlas-packer-cpp](https://github.com/luka712/ris-atlas-packer-cpp) PNG atlas packer.

The managed API wraps the native C ABI (`ris_atlas_packer_*`) through P/Invoke. Builders and atlases own native handles and release them through `IDisposable` / `SafeHandle`. Failures surface as `AtlasPackerException` (or `FileNotFoundException` when an input path is missing).

These bindings follow the same layout as [ris-ktx2-csharp](https://github.com/luka712/ris-ktx2-csharp): a class library, NUnit tests, an example project, and per-RID native libraries under `runtimes/<rid>/native`.

## Repository layout

| Path | Purpose |
| --- | --- |
| [`RisAtlasPacker/`](./RisAtlasPacker) | C# library (`RisAtlasPacker.csproj`). Packaged as NuGet `RisAtlasPacker`. |
| [`RisAtlasPacker.Tests/`](./RisAtlasPacker.Tests) | NUnit tests that pack PNGs and round-trip atlas JSON. |
| [`RisAtlasPacker.Examples.Pack/`](./RisAtlasPacker.Examples.Pack) | Console example that packs a folder of PNGs. |
| [`scripts/`](./scripts) | Fetch native binaries from GitHub releases, or build linux-x64 from source. |

## Requirements

- .NET 10 SDK
- A native `ris_atlas_packer` library for the current RID

Supported RIDs: `win-x64`, `win-arm64`, `linux-x64`, `linux-arm64`, `osx-arm64`. There is no `osx-x64` build.

## Native binaries

Native libraries are **not** built with vcpkg from this repository. They come from prebuilt archives on [ris-atlas-packer-cpp GitHub releases](https://github.com/luka712/ris-atlas-packer-cpp/releases) and are checked in under:

```
RisAtlasPacker/runtimes/<rid>/native/
```

| RID | File |
| --- | --- |
| `linux-x64`, `linux-arm64` | `libris_atlas_packer.so` |
| `win-x64`, `win-arm64` | `ris_atlas_packer.dll` |
| `osx-arm64` | `libris_atlas_packer.dylib` |

When a C++ release exists:

```bash
scripts/fetch-native-binaries.sh           # latest release
scripts/fetch-native-binaries.sh v0.1.0    # specific tag
```

`develop` on the C++ repo publishes pre-release tags (`v<version>-dev.<run>`); `main` publishes releases. This C# repo uses the same split: `develop` publishes preview NuGet packages, `main` publishes releases.

### Current gap

As of this first C# version, [ris-atlas-packer-cpp has no GitHub releases](https://github.com/luka712/ris-atlas-packer-cpp/releases). The checked-in `linux-x64` library was built locally from the `0.1.0` branch so tests and the example can run. The other RIDs are placeholders until upstream release assets exist.

The latest `0.1.0` commit is WIP (format_version 1 JSON). To produce the linux-x64 `.so` used here, the build needed two local workarounds that are **not** committed to the C++ repo:

1. `nlohmann-json` is included by `src/atlas_json.cpp` but is not listed in `vcpkg.json` or linked from `CMakeLists.txt`.
2. `ris_atlas_packer_builder_create` refers to `kMaxPageDimension` without the `ris_atlas_packer_internal` namespace, so the translation unit does not compile as checked in.

Rebuild linux-x64 from source with:

```bash
scripts/build-native-linux-x64.sh
```

## Usage

```csharp
using RisAtlasPacker;

var options = PackOptions.CreateDefault();
options.MaxWidth = 1024;
options.MaxHeight = 1024;
options.Padding = 1;
options.Trim = true;

using var builder = new AtlasBuilder(options);
builder.AddDirectory("sprites");
builder.SetPivot("hero", 0.5f, 0.0f);

using Atlas atlas = builder.Pack();
atlas.Write("out", "atlas");

using Atlas loaded = Atlas.Load("out/atlas.json");
AtlasSprite hero = loaded.FindSprite("hero");
AtlasUv uv = loaded.GetSpriteUv("hero");
```

`Atlas.Load` reads the JSON description only. Page PNG files are not loaded, and a loaded atlas cannot be written until it is packed again.

Directory inputs name sprites by path relative to the input root, with forward slashes and without the extension (`nested/coin`).

## Bound C API

The wrappers cover the C surface in `include/ris_atlas_packer.hpp` on `0.1.0`:

- Options: `ris_atlas_packer_options_init`
- Errors: `ris_atlas_packer_error_string`
- Builder: create, destroy, add PNG file, add directory, set pivot, set nine-slice, pack, matches file
- Atlas: write, load, destroy, page/sprite counts and queries, find sprite, sprite UV, animation count / name / frame

Opaque `ris_atlas_packer_builder` and `ris_atlas_packer_atlas` handles are wrapped in `SafeHandle`.

## Unfinished upstream work

Bind against the C API declared on `0.1.0`, including the format_version 1 types. Several pieces of that branch are still unfinished and are called out here rather than papered over:

- `schema/ris-atlas.schema.json` is referenced by written JSON (`$schema`) but is not in the C++ tree yet.
- C++ tests, CLI flags, README, and CHANGELOG still describe the earlier RisSpriteToolkit JSON shape (`source_rect`, stored UVs, `file_name` / `file_path`).
- Written JSON uses `format_version` 1 (`pages`, `rect`, optional `trim` / `pivot` / `nine_slice`, source `hash`). The reader still accepts legacy toolkit bundles.
- CLI flags for pivot, nine-slice, animations, premultiply, color space, and `--skip-unchanged` are not added yet. The C API already exposes those operations, and the C# wrappers bind them.

## Build and test

```bash
dotnet build RisAtlasPacker.slnx
dotnet test RisAtlasPacker.slnx
dotnet run --project RisAtlasPacker.Examples.Pack
```

## License

See [LICENSE](./LICENSE). The native library is MIT-licensed; see [ris-atlas-packer-cpp](https://github.com/luka712/ris-atlas-packer-cpp).
