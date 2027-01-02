# Version Update Script Guide

## Overview

The `tools/update-versions.sh` script automates the process of updating package versions in `Directory.Packages.props` and the extension's `package.json` based on semantic versioning (semver) principles. It reads the changelogs to determine which packages changed, and automatically determines cascading version bumps for dependent packages.

## Usage

Describe your changes under `## [Unreleased]` in `docs/changelogs`, then run:

```bash
./tools/update-versions.sh [--skip-published-check]
```

### Version Bumps

The most significant unreleased entry of a package determines its version bump:

- `### Breaking Changes` - Major version bump (x.0.0)
- `### Added` - Minor version bump (x.y.0)
- Anything else - Patch version bump (x.y.z)

### Changelogs

The script moves the unreleased entries to a new version section with today's date, and lists updated War3Net dependencies under `### Changed`.

### Submodule

CSharpLua packages are versioned and tagged (`vx.y.z`) in the submodule. The script copies their versions to `Directory.Packages.props`, and leaves their changelog entries unreleased until the submodule version changes.

### Published Version Skipping

GitHub releases are tagged with the highest version published in that release. To keep these tags unique, the script queries NuGet.org and never assigns a version that was previously published by *any* publishable package: after the semver bump, it patch-increments past any taken version. For example, if package A already published 1.0.1, a patch bump of package B from 1.0.0 lands on 1.0.2.

Versions that are only pending in `Directory.Packages.props` (not yet on NuGet.org) are not skipped, so packages bumped before the same release may share a version.

Use `--skip-published-check` to skip the NuGet.org and Visual Studio Marketplace queries (e.g. offline). This risks assigning an already-published version, which breaks release tagging.