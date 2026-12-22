#!/bin/bash
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"

cd "$REPO_ROOT/vscode"

PACKAGE_FILE="war3net-$(node -p "require('./package.json').version").vsix"

npm run package:local -- --out "$PACKAGE_FILE"

if [[ "${1:-}" == "--install" ]]; then
    code --install-extension "$PACKAGE_FILE" --force
fi
