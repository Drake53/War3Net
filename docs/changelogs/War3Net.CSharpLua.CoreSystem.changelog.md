# War3Net.CSharpLua.CoreSystem Changelog

All notable changes to the `War3Net.CSharpLua.CoreSystem` package, newest version first.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project follows [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

_No unreleased changes._

## [v2.0.3] - 2026-03-01

### Added

- Added a package readme.

## v2.0.2 - 2026-01-25

### Fixed

- `CoreSystemProvider.GetCoreSystemFiles` now returns paths that are valid on every platform.

## v2.0.1 - 2025-09-06

### Breaking Changes

- Updated target framework from .NET Standard 1.0 to .NET Standard 2.0.

### Added

- Added `Span`, `ReadOnlySpan`, `MemoryExtensions`, and `Vector`.
- Added the LINQ methods `AsEnumerable`, `MinBy`, `MaxBy`, `Order`, and `OrderDescending`.
- Added `Dictionary.TryAdd`, `HashSet.CopyTo`, `IReadOnlySet`, `Char.IsAsciiLetter`, and `Convert.FromBase64CharArray`.
- Added support for the bitwise operators on Lua 5.2.

### Fixed

- `SortedList.lua`, `SortedDictionary.lua`, and `PriorityQueue.lua` are now packed in the `CoreSystem/Collections` folder, and returned by `CoreSystemProvider.GetCoreSystemFiles`.
- Fixed multiple issues with `HashSet`, including its copy constructor, `UnionWith`, and the deduplication of structs.
- Fixed ordering sequences that contain `null`.
- Fixed `Enumerable.Single` with a predicate.
- Fixed multiple issues with Base64 conversion.
- Fixed `GetCustomAttribute` and `GetCustomAttributes`.
- Fixed `GetHashCode` for `KeyValuePair`, and for values that did not result in an integer.
- Fixed `Enum.HasFlag`.
- Fixed `Clone` for multidimensional arrays.
- Fixed using records as dictionary keys.

## v2.0.0 - 2023-10-09

### Added

- Added `Delegate.CreateDelegate`, `CustomAttributeExtensions`, `DayOfWeek`, and `Type.IsAbstract`.
- Added most of the missing `Math` methods, the missing `MidpointRounding` modes, and `MathF`.
- Added support for default interface methods.

### Fixed

- Fixed rounding of numbers between -1 and -0.5.
- Fixed multiple issues with enum and type members.
- Fixed `Type.MakeGenericType` and `Type.GetGenericArguments`.

## v1.7.18 - 2022-10-25

### Fixed

- Fixed using `OrderBy` on a `Dictionary`.

## v1.7.17 - 2022-08-20

### Added

- Added support for record structs.
- Added support for alignment in interpolated strings.

## v1.7.16 - 2022-04-17

### Fixed

- `GetMethod`, `GetProperty`, and `GetField` now only find members of which the name matches exactly.

## v1.7.15 - 2022-02-13

### Breaking Changes

- The key and value of a `KeyValuePair` are now stored by index, which requires code that was transpiled by `War3Net.CSharpLua` v1.7.15 or later.

### Added

- Added `PriorityQueue`.
- Added support for alignment and format strings in `String.Format`.
- Added support for more format strings in `DateTime.ToString`.

### Changed

- Optimized array creation.

### Fixed

- `Convert` is compatible with Lua 5.1 again.

## v1.7.14 - 2021-09-26

### Added

- Added `SortedList` and `SortedDictionary`.
- Added support for Lua 5.4.

### Changed

- Reimplemented `SortedSet`.

### Fixed

- Fixed `KeyValuePair.ToString`.
- Fixed converting to and from bytes.

## v1.7.11 - 2021-03-26

### Added

- Added `Type.IsArray` and `Type.GetElementType`.

### Fixed

- Fixed the names of generic interfaces.
- Fixed extension methods and properties of generic classes in their own namespace.

## v1.7.10 - 2021-03-16

### Fixed

- Fixed retrieving the interfaces of generic types.

## v1.7.8 - 2021-03-06

### Fixed

- Fixed `Type.GetGenericArguments` for types with multiple type arguments.

## v1.7.4 - 2021-01-30

### Fixed

- Fixed `Thread.Sleep`.
- Fixed invoking a `MethodInfo` that was exported with metadata.

## v1.7.3 - 2021-01-04

### Added

- Added support for auto-properties without a setter.

## v1.7.0 - 2020-11-12

### Added

- Added support for C# 9 records.
- Added support for including the library in a single output file.

### Fixed

- `CoreSystemProvider.GetCoreSystemFiles` now returns `SortedSet.lua`.
- Fixed an infinite loop when loading metadata.

## v1.2.5 - 2020-09-05

### Fixed

- Fixed using `GroupBy` in combination with `Select`.

## v1.2.4 - 2020-06-01

### Added

- Added support for using structs as dictionary keys, and for dictionaries with a custom comparer.
- Added `Queue.TryDequeue` and `FlagsAttribute`.

### Fixed

- Fixed `Task.Factory.StartNew`, and awaiting tasks.
- Fixed the return values of `Matrix4x4.Decompose`.

## v1.2.3 - 2020-05-11

### Added

- Added `SortedSet`.

### Fixed

- Fixed `Task.WhenAll` for tasks without a result.
- Fixed `String.Concat` for character arrays.
- Fixed the name of `File.WriteAllBytes`.
- Fixed `GetCustomAttribute`.

## v1.2.2 - 2020-03-04

### Fixed

- Fixed using `typeof` for types that are not defined by the library.
- Fixed `Activator.CreateInstance` for types without method metadata.

## v1.2.1 - 2020-02-10

### Fixed

- Fixed using LINQ's ordering methods on a `Dictionary`.

## v1.2.0 - 2020-01-10

### Breaking Changes

- Renamed the namespace of the Warcraft III handle types from `War3ApiCommon` to `War3Api.Common`.

## v1.1.2 - 2020-01-09

### Added

- Added `EventArgs`.

## v1.1.1 - 2019-12-31

### Added

- Added the `minimapicon` and `commandbuttoneffect` handle types from Warcraft III patch 1.32.

## v1.1.0 - 2019-12-26

### Breaking Changes

- Base types are now defined with `base` instead of `__inherits__`, which requires code that was transpiled by `War3Net.CSharpLua` v1.5.0 or later.

### Changed

- Optimized the implementation of `Assembly`.

## v1.0.3 - 2019-11-28

### Added

- Added support for awaiting any awaitable type.

## v1.0.2 - 2019-11-10

### Breaking Changes

- Removed the `loadAllFiles` parameter from `CoreSystemProvider.GetCoreSystemFiles`, which now always returns all files.
- Renamed the `Threads` folder to `Threading`.

### Added

- Added `Natives.lua`, which replaces Warcraft III's math natives with faster Lua functions.
- Added support for asynchronous streams.
- Added support for environments in which the `debug` library is not available.

### Fixed

- Fixed operators on nullable types.

## v1.0.1 - 2019-10-21

### Fixed

- The Lua files are now packed in a `CoreSystem` folder that preserves their folder structure.

## v1.0.0 - 2019-10-21

### Added

- Initial release. The CoreSystem Lua files were moved out of the `War3Net.CSharpLua` package into this new package.
- `CoreSystemProvider.GetCoreSystemFiles` returns the paths of the Lua files, in the order in which they must be loaded.

[Unreleased]: https://github.com/Drake53/CSharp.lua/compare/v2.0.3...HEAD
[v2.0.3]: https://github.com/Drake53/CSharp.lua/releases/tag/v2.0.3
