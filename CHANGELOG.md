# Changelog

## [0.1.0] - 2026-12-31

- Initial C# bindings for the ris-atlas-packer C API.
- `AtlasBuilder` and `Atlas` wrappers with `IDisposable` / `SafeHandle`.
- Pack PNG files or directories, write and load atlas JSON, query sprites, pages, UVs, and animations.
- NUnit tests and a console pack example.
- linux-x64 native library built from `ris-atlas-packer-cpp` `0.1.0` for local tests. Other RIDs wait on upstream GitHub release binaries.
