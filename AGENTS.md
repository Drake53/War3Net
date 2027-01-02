# War3Net

## Overview

War3Net is the .NET toolkit for Warcraft III modding (MPQ, BLP, JASS, war3map files, and more). Libraries are published as NuGet packages, and `vscode/` as a VS Code extension. The project targets .NET 6.0 and .NET 10.0 with C# 10.

## Commands

- Build: `dotnet build War3NetStable.slnf -clp:ErrorsOnly --tl:off -v q`

## Testing

- Tests run on VSTest with MSTest 3.
- `-p:ENABLE_FLAKY_TESTS=true` and `-p:ENABLE_ONLINE_TESTS=true` are build-time flags; `--no-build` ignores them.
- Test the extension with `npm --prefix vscode test`.
- Do not write low-value tests; prefer data-driven, round-trip, and regression tests.

## Conventions

- Using directives live in each project's `GlobalUsings.cs`, not in individual files.
- Contributions should be small and atomic: do not mix bug fixes, features, and refactoring in one change.
- Document changes in `docs/changelogs/`; `vscode/CHANGELOG.md` is gitignored.
