#!/bin/bash
set -e

if [ -z "$1" ]; then
  echo "Usage: $0 <solution> [--skip-version-check]"
  exit 1
fi

SOLUTION="$1"
shift

if [ ! -f "$SOLUTION" ]; then
  echo "ERROR: Solution not found: $SOLUTION"
  exit 1
fi

SKIP_VERSION_CHECK=false
[[ "$1" == "--skip-version-check" ]] && SKIP_VERSION_CHECK=true

VERSION_EXTRACTION_FAILURES=0

mkdir -p ./artifacts

RELEASE_MANIFEST=./artifacts/release-manifest.txt

PROJECTS=$(jq -r '.solution.projects[]' "$SOLUTION" | sed 's/\\/\//g' | grep -v "Tests" | tr '\n' ';')

echo "=== Found projects to publish ==="
echo "$PROJECTS" | tr ';' '\n'
echo "=================================="

BUILT_PROJECTS=";"

can_build_project() {
  local project=$1
  local deps=$(dotnet list "$project" reference 2>/dev/null | grep '\.csproj$' | while read -r line; do
    echo "$line" | sed 's/.*[\\\/]//' | sed 's/\.csproj$//'
  done | tr '\n' ' ')

  for dep in $deps; do
    if ! echo "$BUILT_PROJECTS" | grep -q ";$dep;"; then
      return 1
    fi
  done
  return 0
}

REMAINING_PROJECTS="$PROJECTS"
ITERATION=0
MAX_ITERATIONS=20

while [ -n "$REMAINING_PROJECTS" ] && [ $ITERATION -lt $MAX_ITERATIONS ]; do
  ITERATION=$((ITERATION + 1))

  PROJECTS_TO_BUILD=""
  STILL_REMAINING=""

  while IFS= read -r project; do
    if [ -n "$project" ]; then
      if can_build_project "$project"; then
        PROJECTS_TO_BUILD="${PROJECTS_TO_BUILD}${project};"
      else
        STILL_REMAINING="${STILL_REMAINING}${project};"
      fi
    fi
  done < <(echo "$REMAINING_PROJECTS" | tr ';' '\n')

  if [ -z "$PROJECTS_TO_BUILD" ] && [ -n "$STILL_REMAINING" ]; then
    echo ""
    echo "ERROR: Circular dependency detected or unable to resolve dependencies"
    echo "Projects that cannot be built:"
    echo "$STILL_REMAINING" | tr ';' '\n' | while read -r p; do
      if [ -n "$p" ]; then
        echo "  - $(basename $(dirname "$p"))"
        echo "    Dependencies: $(dotnet list "$p" reference 2>/dev/null | grep -E "^\s+.*\.csproj" | sed 's/.*[\\\/]//' | sed 's/\.csproj.*//' | tr '\n' ' ')"
      fi
    done
    echo "Already built: $BUILT_PROJECTS"
    exit 1
  fi

  echo ""
  echo "Projects to build in iteration $ITERATION:"
  if [ -n "$PROJECTS_TO_BUILD" ]; then
    OLD_IFS="$IFS"
    IFS=';'
    for p in $PROJECTS_TO_BUILD; do
      [ -n "$p" ] && echo "  - $(basename $(dirname "$p"))"
    done
    IFS="$OLD_IFS"
  else
    echo "  (none)"
  fi

  PROJECTS_TO_PACK=""

  while IFS= read -r project; do
    if [ -z "$project" ]; then continue; fi
    PROJECT_NAME=$(basename $(dirname "$project"))

    if [ "$SKIP_VERSION_CHECK" = true ]; then
      echo "Building $PROJECT_NAME (version check skipped)..."
      SHOULD_BUILD=true
    else
      PACKAGE_ID=$(dotnet msbuild "$project" -getProperty:PackageId -p:Configuration=Release 2>/dev/null | tail -1)

      if [ -z "$PACKAGE_ID" ]; then
        PACKAGE_ID="$PROJECT_NAME"
      fi

      if [[ "$project" == *submodules/* ]]; then
        VERSION=$(dotnet msbuild "$project" -getProperty:Version -p:Configuration=Release -nologo 2>/dev/null | grep -v "^$" | tail -1)
      else
        VERSION=$(dotnet msbuild "$project" -t:SetProjectVersionsFromCentralPackageManagement -getProperty:PackageVersion -p:Configuration=Release -nologo 2>/dev/null | grep -v "^$" | tail -1)
      fi

      if [ -z "$VERSION" ]; then
        echo "❌ ERROR: Could not extract version from $PACKAGE_ID, skipping"
        if [[ "$project" == *submodules/* ]]; then
          echo "  Make sure the project has a <Version> property defined"
        else
          echo "  Make sure the project has a version defined in Directory.Packages.props"
        fi
        VERSION_EXTRACTION_FAILURES=$((VERSION_EXTRACTION_FAILURES + 1))
        SHOULD_BUILD=false
      else
        echo "Checking if $PACKAGE_ID $VERSION exists on NuGet.org..."

        API_URL="https://api.nuget.org/v3/registration5-semver1/${PACKAGE_ID,,}/index.json"

        if response=$(curl -s -f "$API_URL" 2>/dev/null); then
          if echo "$response" | grep -q "\"$VERSION\""; then
            echo "  ⚪ Already exists on NuGet.org, skipping build"
            SHOULD_BUILD=false
          else
            echo "  🟢 New version, will build"
            SHOULD_BUILD=true
          fi
        else
          echo "  🟢 New package, will build"
          SHOULD_BUILD=true
        fi
      fi
    fi

    if [ "$SHOULD_BUILD" = true ]; then
      PROJECTS_TO_PACK="${PROJECTS_TO_PACK}${project};"
      if [ "$SKIP_VERSION_CHECK" = false ]; then
        if [[ "$project" == *submodules/* ]]; then
          PACKAGE_SOURCE=submodule
        else
          PACKAGE_SOURCE=repository
        fi
        echo "$PACKAGE_ID $VERSION $PACKAGE_SOURCE" >> "$RELEASE_MANIFEST"
      fi
    fi

    BUILT_PROJECTS="${BUILT_PROJECTS}${PROJECT_NAME};"
  done < <(echo "$PROJECTS_TO_BUILD" | tr ';' '\n')

  if [ -n "$PROJECTS_TO_PACK" ]; then
    SOLUTION_DIR=$(dirname "$SOLUTION")
    SOLUTION_FILE=$(basename "$(jq -r '.solution.path' "$SOLUTION")")
    ITER_SLNF="$SOLUTION_DIR/.iter-$ITERATION.slnf"
    echo "$PROJECTS_TO_PACK" | tr ';' '\n' | grep -v '^$' \
      | jq -R -s --arg sol "$SOLUTION_FILE" \
          'split("\n") | map(select(length > 0)) | {solution: {path: $sol, projects: .}}' \
      > "$ITER_SLNF"

    COUNT=$(echo "$PROJECTS_TO_PACK" | tr ';' '\n' | grep -cv '^$')
    dotnet restore "$ITER_SLNF" -p:PUBLISH=true -p:Configuration=Release --verbosity minimal --force

    dotnet build "$ITER_SLNF" -p:PUBLISH=true -p:WarningLevel=0 -p:RunAnalyzers=false --configuration Release --no-restore --verbosity minimal

    dotnet pack "$ITER_SLNF" -p:PUBLISH=true --configuration Release --no-build --output ./artifacts --verbosity minimal

    rm -f "$ITER_SLNF"
  fi

  dotnet nuget locals temp -c

  REMAINING_PROJECTS="$STILL_REMAINING"
done

if [ $ITERATION -eq $MAX_ITERATIONS ]; then
  echo "Error: Maximum iterations reached. Possible circular dependency."
  exit 1
fi

PACKAGE_COUNT=$(ls ./artifacts/*.nupkg 2>/dev/null | wc -l)

echo ""
echo "=== Build Summary ==="
echo "Successfully created $PACKAGE_COUNT package(s)"

if [ $VERSION_EXTRACTION_FAILURES -gt 0 ]; then
  echo ""
  echo "❌ ERROR: Failed to extract version for $VERSION_EXTRACTION_FAILURES project(s)"
  exit 1
fi

if [ "$SKIP_VERSION_CHECK" = false ]; then
  if [ $PACKAGE_COUNT -eq 0 ]; then
      echo ""
      echo "No new packages to release (all packages are up-to-date)"
      exit 1
  fi

  echo ""
  echo "Creating release archive with new packages..."
  find ./artifacts -name "*.nupkg" | zip -j "artifacts/Packages.zip" -@
  echo "Created: artifacts/Packages.zip"
fi