# War3Net.CSharpLua Changelog

All notable changes to the `War3Net.CSharpLua` package, newest version first.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project follows [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

_No unreleased changes._

## [v2.0.4] - 2026-10-10

### Security

- Updated the vulnerable `NuGet.Packaging` dependency from v5.11.6 to v6.14.3.

## [v2.0.3] - 2026-03-01

### Added

- Added a package readme.

### Changed

- Updated `NuGet.Packaging` from v5.3.0 to v5.11.6.

## v2.0.2 - 2026-01-25

### Fixed

- `LuaRenderer.RenderIf`, `RenderElseIf`, and `RenderElse` now write a new line and update the indentation.
- NuGet packages are now found on case-sensitive file systems.

## v2.0.1 - 2025-09-06

### Breaking Changes

- Removed the obsolete `CSharpLua.CoreSystemProvider`; use the one in `War3Net.CSharpLua.CoreSystem` instead.
- The `IsFromCode`, `IsFromAssembly`, and `IsAbsoluteFromCode` extension methods in `Utility` are now instance methods of `LuaSyntaxGenerator`.

### Added

- Added support for `stackalloc`, `Span<T>`, `ReadOnlySpan<T>`, and `params ReadOnlySpan<T>`.
- Added support for `continue` in a `foreach` loop that deconstructs its elements.
- Added support for `Unsafe.As<T>`.
- Added support for the LINQ methods `AsEnumerable`, `MinBy`, `MaxBy`, `Order`, and `OrderDescending`.
- Added support for response files in the compiler arguments.

### Changed

- Improved the performance of looking up `@CSharpLua` attributes.
- Partial type declarations are now sorted, which makes the output deterministic.
- Updated `Microsoft.CodeAnalysis.CSharp` from v4.6.0 to v4.12.0.

### Fixed

- `for` loops that modify the loop variable, or use it as an `out` or `ref` argument, are now transpiled to `while` loops.
- Compound assignment to a property with a custom accessor now preserves operator precedence.
- A `using` declaration no longer makes the containing method return `nil`.
- `HasValue` and `GetValueOrDefault` on nullable structs and enums are no longer called in the wrong order.
- Overloaded interface methods are now disambiguated.
- The order of the input files no longer causes runtime errors.
- Duplicate module names are now disambiguated.
- Nested records are no longer skipped.
- Fixed a compiler crash for target-typed `new` expressions for tuples and type parameters.
- Fixed a compiler crash for structs in named tuples in anonymous methods.
- Fixed a compiler crash for aggressive inlining in indexers.
- Fixed type patterns in `switch` statements, and `switch` statements on tuples.
- Fixed default tuple values.
- Fixed deconstruction with struct elements.
- Fixed extension `Add` methods in collection initializers.
- Fixed assignments in `while` conditions.

## v2.0.0 - 2023-10-09

### Breaking Changes

- Property templates now use `{this}` instead of `{0}` to refer to the instance.
- Using the obsolete `CSharpLua.CoreSystemProvider` is now a compile error.

### Added

- Added the `@CSharpLua.Get` and `@CSharpLua.Set` attributes, for templating the accessors of a property.
- Added support for `@CSharpLua.Template` on implicit and explicit conversion operators.
- Added support for `CustomAttributeExtensions` and `Type.IsAbstract`.
- Added support for default interface methods.

### Changed

- The number of temporary variables in a method is no longer limited.
- Updated `Microsoft.CodeAnalysis.CSharp` from v4.4.0 to v4.6.0.
- Updated `ICSharpCode.Decompiler` from v7.2.1.6856 to v8.0.0.7345.

### Fixed

- XML documentation files with duplicate types, duplicate members, or members without content no longer cause exceptions.
- Fixed multiple issues with enum and type members.
- Fixed incorrect conditions for `do`-`while` loops.
- Fixed method groups and pattern variables in conditional expressions.
- Fixed the `??` operator in object initializers.

## v1.7.20 - 2022-12-25

### Added

- Added support for file-scoped namespaces.
- Added support for mixing declarations and existing variables in a deconstruction.
- Added support for `CallerArgumentExpressionAttribute`.

### Changed

- Updated `ICSharpCode.Decompiler` from v6.2.1.6137 to v7.2.1.6856.

## v1.7.19 - 2022-12-20

### Added

- Added support for record structs.
- Added support for alignment in interpolated strings.
- Added a `PackageHelper.EnumeratePackages` overload that takes package ids and version ranges.

### Changed

- Updated `Microsoft.CodeAnalysis.CSharp` from v4.2.0 to v4.4.0.

### Fixed

- Object initializers can now be nested in a `params` argument, and can now initialize read-only collection properties.
- Multiple objects with an initializer can now be created in an array initializer.
- Lambdas with comments in an array initializer no longer result in invalid Lua code.
- Templates that use `{this}` can now be called from within their own class.
- Templates of methods in referenced libraries are no longer ignored.
- Fixed format specifiers in interpolated strings.
- Fixed multiple issues with implicit conversion operators.
- Fixed interfaces with get-only properties.
- Fixed conditional access to methods with a `ref` argument.
- Fixed `is not` type patterns.

## v1.7.18 - 2022-10-25

_No functional changes; version bumped to align with the `War3Net.CSharpLua.CoreSystem` v1.7.18 release._

## v1.7.17 - 2022-08-20

### Changed

- Updated `Microsoft.CodeAnalysis.CSharp` from v4.0.1 to v4.2.0.

## v1.7.16 - 2022-04-17

_No functional changes; version bumped to align with the `War3Net.CSharpLua.CoreSystem` v1.7.16 release._

## v1.7.15 - 2022-02-13

### Breaking Changes

- The transpiled code now accesses the key and value of a `KeyValuePair` by index, which requires `War3Net.CSharpLua.CoreSystem` v1.7.15 or later.

### Added

- Added `RenderIf`, `RenderElseIf`, `RenderElse`, `RenderEnd`, `RenderFunctionDeclarator`, and `RenderLoop` to `LuaRenderer`.
- The `LuaRenderer.Render` overloads for expression, return, local declaration, if, and short comment statements are now public.
- Added support for `PriorityQueue`.

### Changed

- `LuaRenderer` now uses the `NewLine` of its `TextWriter`, instead of always writing `\n`.
- Optimized array creation.
- Updated `Microsoft.CodeAnalysis.CSharp` from v3.11.0 to v4.0.1.

### Fixed

- Fixed nullable properties using the wrong object name.

## v1.7.14 - 2021-09-26

### Added

- Added support for Lua 5.4.
- Added support for `SortedSet`, `SortedList`, and `SortedDictionary`.

### Changed

- Removed the special handling of protobuf-net types.
- Updated `Microsoft.CodeAnalysis.CSharp` from v3.9.0 to v3.11.0.

### Fixed

- Functions no longer exceed Lua's limit of 60 upvalues.
- Generic method groups and extension methods can now be used as delegates.
- Enums nested in a partial class are no longer lost.
- LINQ `group by` clauses no longer cause the compiler to hang.
- Fixed array and object initializers that caused exceptions.
- Fixed calling a method with a `CallerMemberName` parameter from a setter.
- Fixed `ref` and `out` arguments resulting in invalid Lua code.
- Fixed prefix increment and decrement of array elements.
- Fixed multiple issues with compiling CsvHelper and Google.Protobuf.

## v1.7.13 - 2021-04-08

### Changed

- Updated `Microsoft.CodeAnalysis.CSharp` from v3.8.0 to v3.9.0.

### Fixed

- Fixed `base` access to properties that are not overridden.

## v1.7.12 - 2021-04-06

### Fixed

- Fixed the null-forgiving operator.
- Reverted the change from v1.7.8 that passed the instance to the template of a non-static method.

## v1.7.11 - 2021-03-26

### Added

- Added an option to disable concurrent compilation.

### Fixed

- Fixed extension methods and properties of generic classes in their own namespace.

## v1.7.10 - 2021-03-14

### Fixed

- Project references with different relative paths to the same `.csproj` file are no longer treated as different projects.

## v1.7.9 - 2021-03-07

### Fixed

- Assembly attributes are now removed from decompiled packages.
- References between decompiled packages can now be resolved.

## v1.7.8 - 2021-03-06

### Added

- Added support for `@CSharpLua.Template` on non-static methods and properties.

### Fixed

- Fixed record inheritance.
- Fixed incorrect output for the `?.` operator.

## v1.7.7 - 2021-02-21

### Changed

- The `Compiler` constructor now also takes packages to exclude from decompilation, and supports `*` and `?` wildcards.

## v1.7.5 - 2021-02-20

### Breaking Changes

- Removed `Compiler.IsDecompilePackageLibs`. The packages to decompile must now be passed to the `Compiler` constructor.

### Added

- Added support for `extern` operators.

### Changed

- Decompiled source files are now saved in the user's documents folder, instead of the NuGet package folder.
- Updated `ICSharpCode.Decompiler` from v5.0.2.5153 to v6.2.1.6137.

## v1.7.4 - 2021-01-30

### Fixed

- Fixed the handling of `ConditionalAttribute`.
- Names in metadata are now sorted in the same way in C# and Lua.

## v1.7.3 - 2021-01-04

### Added

- Added an attribute for emitting `params` parameters as Lua's `...`.

### Changed

- The indentation can now be set to zero.
- Documentation comments that only contain `@CSharpLua` attributes no longer result in empty comments.
- Get-only auto-properties no longer generate a setter, which requires `War3Net.CSharpLua.CoreSystem` v1.7.3 or later.

### Fixed

- Fixed default parameter values.
- Fixed compound assignment to nullable properties.

## v1.7.1 - 2020-12-15

### Added

- Added overloads of `Compiler.CompileSingleCode` and the `LuaSyntaxGenerator` constructor that take libraries and metadata as streams.
- Added `ForceWhitespaceAfterOperator` and `RenderAsFunctionDefinition` to the Lua syntax classes, for customizing how prefix operators and functions are rendered.

### Changed

- Trailing `nil` arguments are now only removed from calls to methods in Lua modules.
- Updated `Microsoft.CodeAnalysis.CSharp` from v3.7.0 to v3.8.0.

## v1.7.0 - 2020-11-12

### Added

- Added support for C# 9 records, target-typed `new` expressions, and pattern matching enhancements.
- Added `Compiler.Include`, for including the CoreSystem library in the output.

### Changed

- Updated `Microsoft.CodeAnalysis.CSharp` from v3.5.0 to v3.7.0.

### Fixed

- Functions no longer exceed Lua's limit of 200 local variables.
- Templates that use `{0}` for a property setter no longer cause an exception.

## v1.6.2 - 2020-09-05

### Added

- `ProjectHelper` is now public.

### Changed

- Optimized `params` arguments that are empty.

### Fixed

- Methods now run out of temporary variables less quickly.

## v1.6.1 - 2020-06-01

### Breaking Changes

- `PackageHelper` now uses the new `PackageReferenceModel` class, instead of tuples.

### Added

- Added `Compiler.IsDecompilePackageLibs`, for decompiling referenced packages so that they can be transpiled.
- When compiling a project to a single file, the output now starts with a list of the packages that were used.

### Changed

- Added a dependency on `ICSharpCode.Decompiler` v5.0.2.5153.
- Symbols with the `@CSharpLua.Ignore` attribute are now treated as if they are from a referenced assembly.

### Fixed

- Fixed the lifetime of variables captured in a `for` loop.
- Fixed an exception when initializing a field from the constructor.
- Fixed inline Lua code being lost in `switch` sections.
- Fixed exporting the attributes of enums.
- Fixed the parsing of `@CSharpLua` attributes.

## v1.6.0 - 2020-05-11

### Added

- Added `Compiler.CompileSingleFile` and `LuaSyntaxGenerator.GenerateSingleFile` overloads that write to a `Stream`.
- Added an option to export references to enums.

### Changed

- Updated `Microsoft.CodeAnalysis.CSharp` from v3.3.1 to v3.5.0.

### Fixed

- Fixed `break` statements in `while` loops resulting in an infinite loop.
- Fixed casts from enums to numbers.
- Fixed properties with a tuple type.
- Fixed the template for `Enumerable.Single`.

## v1.5.11 - 2020-04-21

### Fixed

- Compiling multiple times in the same process no longer fails because of field templates from a previous compilation.

## v1.5.10 - 2020-03-04

### Fixed

- Fixed multiple `return` statements being generated in a row.
- Fixed casts that resulted in invalid Lua code.
- Fixed an exception when compiling nested `using` statements.
- Fixed overriding methods of `MemoryStream`.
- Fixed the `&` and `|` operators on enums.

## v1.5.9 - 2020-02-09

### Fixed

- Fixed missing imports for namespaces that exist in both the source code and a referenced assembly.
- Fixed exporting methods with a `params` parameter.

## v1.5.8 - 2020-01-21

### Fixed

- Lambdas with an expression body no longer result in invalid Lua syntax.
- Fixed loading XML documentation files when a class has no documentation, but its members do.

## v1.5.7 - 2020-01-10

### Added

- Added `CompilationErrorException.EmitResult`, and a constructor that takes an `EmitResult`.

### Changed

- Removed the dependency on `War3Net.CodeAnalysis.Common`.

## v1.5.6 - 2020-01-09

### Changed

- Source files are now parsed and compiled concurrently.

### Fixed

- Fixed events with expression-bodied accessors.
- Fixed conflicts between shortened namespace names.

## v1.5.5 - 2020-01-03

### Fixed

- Fixed an exception when loading an XML documentation file in which a class has no documentation.

## v1.5.4 - 2020-01-01

### Added

- `@CSharpLua.Template` attributes are now loaded from the XML documentation files of referenced packages.

## v1.5.0 - 2019-12-26

### Breaking Changes

- The transpiled code now uses `base` instead of `__inherits__` to define base types, which requires `War3Net.CSharpLua.CoreSystem` v1.1.0 or later.

### Added

- Assembly attributes are now exported.
- A list of source files can now be used as input.

### Changed

- The target framework of a package can now be omitted when the package only has a single target framework.

### Fixed

- Fixed the `?.` and `??` operators.
- Fixed compound assignment for the bit shift operators.
- Static methods no longer exceed Lua's limit for local variables.

## v1.4.0 - 2019-11-28

### Added

- Added the `@CSharpLua.Template` attribute, for methods and fields.
- Added support for awaiting any awaitable type.
- Added `Compiler.IsCommentsDisabled`, for omitting comments from the output.
- A single source file can now be used as input.

### Changed

- Optimized the conversion of enums to strings.

### Fixed

- Packages without a compatible target framework no longer cause an exception.
- Fixed interpolated verbatim strings.
- Fixed property patterns.
- Fixed the base type of partial types.
- Fixed generic extension methods.

## v1.3.0.1 - 2019-11-19

### Fixed

- The target framework is now set for packages that are referenced by another package.

## v1.3.0 - 2019-11-10

### Breaking Changes

- Removed `LuaArgumentSyntax` and `LuaParameterSyntax`.

### Added

- Added support for asynchronous streams.
- `PackageHelper` is now public, and has a new `GetLibs` method to get the assemblies of a package without a `.csproj` file.

### Changed

- `CoreSystemProvider` is now obsolete.

### Fixed

- Fixed the `+=` and `-=` operators for events.
- Fixed operators on nullable types.
- Fixed verbatim strings that contain square brackets.
- Fixed the bitwise complement operator for Lua 5.1.

## v1.2.0 - 2019-10-21

### Breaking Changes

- The CoreSystem Lua files are no longer included in this package. They have been moved to the new `War3Net.CSharpLua.CoreSystem` package.

### Changed

- `System.xml` is now embedded in the assembly.

### Fixed

- Fixed passing array elements by reference.
- Empty constructors are no longer ignored when a class has multiple constructors.

## v1.1.2 - 2019-10-16

### Fixed

- `System.xml` and the CoreSystem Lua files are now copied to the output directory.

## v1.1.1 - 2019-10-15

### Fixed

- `System.xml` is now included in the package.

## v1.1.0 - 2019-10-15

### Added

- Initial release of the War3Net fork of [CSharp.lua](https://github.com/yanghuan/CSharp.lua), with edits to make it compatible with Warcraft III Lua maps.
- Added support for calling native Lua functions from C#, using `NativeLuaMemberAttribute`.
- Added support for using a `.csproj` file as input, including its project and package references.
- Added support for compiling to a single output file.

[Unreleased]: https://github.com/Drake53/CSharp.lua/compare/v2.0.4...HEAD
[v2.0.4]: https://github.com/Drake53/CSharp.lua/releases/tag/v2.0.4
[v2.0.3]: https://github.com/Drake53/CSharp.lua/releases/tag/v2.0.3
