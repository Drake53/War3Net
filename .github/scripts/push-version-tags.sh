#!/bin/bash
set -e

read -ra TAGS <<< "$VERSION_TAGS"

for TAG in "${TAGS[@]}"; do
  git tag "$TAG"
done

git push --atomic origin "${TAGS[@]/#/refs/tags/}"