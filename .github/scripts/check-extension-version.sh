#!/bin/bash
set -e

EXTENSION_ID=$(jq -r '"\(.publisher).\(.name)"' vscode/package.json)
EXTENSION_VERSION=$(jq -r '.version' vscode/package.json)
PUBLISHED_EXTENSION=$(npx --prefix vscode --no-install vsce show "$EXTENSION_ID" --json)

if grep -qF "\"version\": \"$EXTENSION_VERSION\"" <<< "$PUBLISHED_EXTENSION"; then
  echo "⚪ $EXTENSION_ID $EXTENSION_VERSION already exists, skipping build"
  echo "is_new=false" >> "$GITHUB_OUTPUT"
else
  echo "🟢 $EXTENSION_ID $EXTENSION_VERSION is new, will build"
  echo "is_new=true" >> "$GITHUB_OUTPUT"
fi