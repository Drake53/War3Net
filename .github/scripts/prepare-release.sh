#!/bin/bash
set -e

MANIFEST=./artifacts/release-manifest.txt
if ! grep -qv ' submodule$' "$MANIFEST"; then
  echo "ERROR: $MANIFEST has no repository packages; nothing to release."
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

VERSION_TAGS=$(sed 's/^/v/' <<< "$RELEASED_VERSIONS" | sort -u | paste -sd ' ')

HAS_EXISTING_TAG=false
for VERSION_TAG in $VERSION_TAGS; do
  if git rev-parse -q --verify "refs/tags/$VERSION_TAG" >/dev/null; then
    echo "ERROR: Tag $VERSION_TAG already exists."
    HAS_EXISTING_TAG=true
  fi
done

if [ "$HAS_EXISTING_TAG" = true ]; then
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
echo "VERSION_TAGS=$VERSION_TAGS" >> "$GITHUB_ENV"
echo "Release tag: $RELEASE_TAG"
echo "Version tags: $VERSION_TAGS"