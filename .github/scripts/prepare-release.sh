#!/bin/bash
set -e

MANIFEST=./artifacts/release-manifest.txt
if [ ! -s "$MANIFEST" ]; then
  echo "ERROR: $MANIFEST is missing or empty; nothing to release."
  exit 1
fi

echo "=== Release manifest ==="
cat "$MANIFEST"

RELEASED_VERSIONS=$(awk '$3 != "submodule" {print $2}' "$MANIFEST")
if [ "$EXTENSION_IS_NEW" = true ]; then
  EXTENSION_VERSION=$(jq -r '.version' vscode/package.json)
  RELEASED_VERSIONS+=$'\n'"$EXTENSION_VERSION"
fi

RELEASE_VERSION=$(sed 's/-/~/' <<< "$RELEASED_VERSIONS" | sort -V | tail -n1 | sed 's/~/-/')
RELEASE_TAG="v$RELEASE_VERSION"

if git rev-parse -q --verify "refs/tags/$RELEASE_TAG" >/dev/null; then
  echo "ERROR: Tag $RELEASE_TAG already exists."
  echo "This usually means a previous release with this tag was created but its NuGet push failed,"
  echo "or a pending version bump duplicated an already-tagged version."
  echo "Either delete the stale tag/release, or bump the affected package(s) again."
  exit 1
fi

{
  echo "## Packages published in this release"
  echo ""
  sort "$MANIFEST" | while read -r id ver source; do
    echo "- [$id $ver](https://www.nuget.org/packages/$id/$ver)"
  done
  if [ "$EXTENSION_IS_NEW" = true ]; then
    EXTENSION_ID=$(jq -r '"\(.publisher).\(.name)"' vscode/package.json)
    EXTENSION_DISPLAY_NAME=$(jq -r '.displayName' vscode/package.json)
    echo ""
    echo "## VS Code extension published in this release"
    echo ""
    echo "- [$EXTENSION_DISPLAY_NAME $EXTENSION_VERSION](https://marketplace.visualstudio.com/items?itemName=$EXTENSION_ID)"
  fi
} > ./artifacts/release-notes.md

echo "RELEASE_TAG=$RELEASE_TAG" >> "$GITHUB_ENV"
echo "Release tag: $RELEASE_TAG"