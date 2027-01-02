#!/bin/bash
set -e

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PACKAGES_PROPS_FILE="$REPO_ROOT/Directory.Packages.props"
EXTENSION_PACKAGE_ID="War3Net.Toolkit.Wasm"
EXTENSION_PROJECT_PATH="src/War3Net.Toolkit.Wasm/War3Net.Toolkit.Wasm.csproj"
CHANGELOGS_DIRECTORY="$REPO_ROOT/docs/changelogs"
REPOSITORY_URL="https://github.com/Drake53/War3Net"
SUBMODULE_REPOSITORY_URL="https://github.com/Drake53/CSharp.lua"
NO_UNRELEASED_CHANGES="_No unreleased changes._"

cd "$REPO_ROOT"

if [ ! -f "$PACKAGES_PROPS_FILE" ]; then
    echo "Error: Directory.Packages.props not found at $PACKAGES_PROPS_FILE"
    exit 1
fi

increment_version() {
    local version=$1
    local change_type=$2

    local major=$(echo "$version" | cut -d'.' -f1)
    local minor=$(echo "$version" | cut -d'.' -f2)
    local patch=$(echo "$version" | cut -d'.' -f3)

    case "$change_type" in
        "breaking")
            major=$((major + 1))
            minor=0
            patch=0
            ;;
        "feature")
            minor=$((minor + 1))
            patch=0
            ;;
        "fix")
            patch=$((patch + 1))
            ;;
        *)
            echo "Error: Invalid change type '$change_type'. Use: breaking, feature, or fix"
            exit 1
            ;;
    esac

    echo "$major.$minor.$patch"
}

get_current_version() {
    local package_id=$1

    local version=$(grep "Include=\"$package_id\"" "$PACKAGES_PROPS_FILE" | sed 's/.*Version="\([^"]*\)".*/\1/')

    if [ -z "$version" ]; then
        echo "Error: Could not find version for package '$package_id' in Directory.Packages.props"
        exit 1
    fi

    echo "$version"
}

update_version_in_props() {
    local package_id=$1
    local new_version=$2

    sed -i "s|\(Include=\"$package_id\" Version=\"\)[^\"]*\(\"\)|\1$new_version\2|" "$PACKAGES_PROPS_FILE"

    echo "Updated $package_id to $new_version"
}

update_extension_version() {
    local extension_version
    extension_version=$(get_current_version "$EXTENSION_PACKAGE_ID") || exit 1

    npm --prefix "$REPO_ROOT/vscode" version "$extension_version" --no-git-tag-version --allow-same-version > /dev/null

    echo "Set VS Code extension version to $extension_version"
}

declare -A published_versions
SKIP_PUBLISHED_CHECK=false

fetch_published_extension_versions() {
    local extension_id
    extension_id=$(jq -r '"\(.publisher).\(.name)"' "$REPO_ROOT/vscode/package.json") || exit 1

    npx --prefix "$REPO_ROOT/vscode" --no-install vsce show "$extension_id" --json | jq -er '.versions[].version' || {
        echo "Error: Failed to get published versions of '$extension_id' from the Visual Studio Marketplace." >&2
        echo "Re-run with --skip-published-check to bypass (risk: may assign an already-published version)." >&2
        exit 1
    }
}

fetch_published_versions() {
    local package_id=$1
    local url="https://api.nuget.org/v3-flatcontainer/${package_id,,}/index.json"

    local response http_code body
    response=$(curl -sS --max-time 30 --retry 3 -w $'\n%{http_code}' "$url") || {
        echo "Error: Failed to reach NuGet.org for '$package_id' ($url)." >&2
        echo "Re-run with --skip-published-check to bypass (risk: may assign an already-published version)." >&2
        exit 1
    }
    http_code=${response##*$'\n'}
    body=${response%$'\n'*}

    case "$http_code" in
        200)
            echo "$body" | tr -d ' \n\r\t' | sed 's/.*\[//; s/\].*//' | tr ',' '\n' | tr -d '"'
            ;;
        404)
            ;;
        *)
            echo "Error: NuGet.org returned HTTP $http_code for '$package_id' ($url)." >&2
            echo "Re-run with --skip-published-check to bypass (risk: may assign an already-published version)." >&2
            exit 1
            ;;
    esac
}

load_published_versions() {
    if [ "$SKIP_PUBLISHED_CHECK" = true ]; then
        echo "WARNING: Skipping NuGet.org and Visual Studio Marketplace published-version checks (--skip-published-check)." >&2
        return
    fi

    echo "=== Fetching published versions from NuGet.org ==="
    local project_path package_id versions v count
    while IFS= read -r project_path; do
        [ -n "$project_path" ] || continue
        package_id=$(get_project_package_id "$project_path")
        if [ -z "$package_id" ]; then
            echo "Error: Could not resolve PackageId for '$project_path'." >&2
            echo "Hint: ensure git submodules are initialized (git submodule update --init)." >&2
            exit 1
        fi
        versions=$(fetch_published_versions "$package_id") || exit 1
        count=0
        while IFS= read -r v; do
            if [ -n "$v" ]; then
                published_versions["$v"]=1
                count=$((count + 1))
            fi
        done <<< "$versions"
        echo "  $package_id: $count published version(s)"
    done <<< "$(get_all_projects)"

    echo "=== Fetching published extension versions from the Visual Studio Marketplace ==="
    versions=$(fetch_published_extension_versions) || exit 1
    while IFS= read -r v; do
        published_versions["$v"]=1
    done <<< "$versions"

    echo "  Total distinct taken versions: ${#published_versions[@]}"
}

find_available_version() {
    local version=$1
    local skipped=()
    while [ -n "${published_versions[$version]+x}" ]; do
        skipped+=("$version")
        version=$(increment_version "$version" "fix")
    done
    if [ ${#skipped[@]} -gt 0 ]; then
        echo "  Skipping already-published version(s): ${skipped[*]} -> using $version" >&2
    fi
    echo "$version"
}

declare -A project_dependencies_cache
declare -A project_package_id_cache

preload_all_dependencies() {
    local projects=$(get_versioned_projects)
    while IFS= read -r project_path; do
        if [ -n "$project_path" ] && [ -z "${project_dependencies_cache[$project_path]}" ]; then
            local deps_array=()
            while IFS= read -r line; do
                if [[ "$line" == *.csproj ]]; then
                    local ref_project_path=$(echo "$line" | sed 's/^[[:space:]]*//' | sed 's/[[:space:]]*$//' | sed 's/\\/\//g')
                    if [ ! -f "$ref_project_path" ]; then
                        ref_project_path="$(dirname "$project_path")/$ref_project_path"
                    fi

                    if [ -f "$ref_project_path" ]; then
                        local package_id=$(get_project_package_id "$ref_project_path")
                        if [ -n "$package_id" ] && [[ "$package_id" == War3Net* ]]; then
                            deps_array+=("$package_id")
                        fi
                    fi
                fi
            done <<< "$(dotnet list "$project_path" reference 2>/dev/null)"

            local deps_result=$(printf '%s\n' "${deps_array[@]}" | sort -u | tr '\n' ' ' | sed 's/ $//')
            project_dependencies_cache["$project_path"]="$deps_result"
        fi
    done <<< "$projects"
}

get_project_package_id() {
    local project_path=$1

    if [ -n "${project_package_id_cache[$project_path]}" ]; then
        echo "${project_package_id_cache[$project_path]}"
        return
    fi

    if [ ! -f "$project_path" ]; then
        project_package_id_cache["$project_path"]=""
        return
    fi

    local package_id=$(grep "<PackageId>" "$project_path" | sed 's/.*<PackageId>\(.*\)<\/PackageId>.*/\1/' | head -n1)
    if [ -z "$package_id" ]; then
        local project_name=$(basename "$(dirname "$project_path")")
        if [[ "$project_name" == War3Net* ]]; then
            package_id="$project_name"
        fi
    fi

    project_package_id_cache["$project_path"]="$package_id"
    echo "$package_id"
}

get_project_dependencies() {
    echo "${project_dependencies_cache[$1]}"
}

get_all_projects() {
    grep '\.csproj"' "$REPO_ROOT/War3NetPublish.slnf" | sed 's/.*"\(.*\)".*/\1/' | sed 's/\\/\//g'
}

get_versioned_projects() {
    get_all_projects
    echo "$EXTENSION_PROJECT_PATH"
}

determine_version_bumps() {
    declare -A version_bumps
    declare -A processed
    local package_id change_type dependency_id project_path dependencies
    local remaining_projects still_remaining

    while IFS=':' read -r package_id change_type; do
        version_bumps["$package_id"]="$change_type"
    done <<< "$DIRECT_UPDATES"

    mapfile -t remaining_projects <<< "$(get_versioned_projects)"

    while [ ${#remaining_projects[@]} -gt 0 ]; do
        still_remaining=()

        for project_path in "${remaining_projects[@]}"; do
            dependencies=$(get_project_dependencies "$project_path")
            for dependency_id in $dependencies; do
                if [ -z "${processed[$dependency_id]}" ]; then
                    still_remaining+=("$project_path")
                    continue 2
                fi
            done

            package_id=$(get_project_package_id "$project_path")
            for dependency_id in $dependencies; do
                case "${version_bumps[$package_id]}:${version_bumps[$dependency_id]}" in
                    ":"?*|"fix:feature"|"fix:breaking"|"feature:breaking")
                        version_bumps["$package_id"]="${version_bumps[$dependency_id]}"
                        echo "  → $package_id needs ${version_bumps[$package_id]} update due to $dependency_id" >&2
                        ;;
                esac
            done
            processed["$package_id"]=true
        done

        if [ ${#still_remaining[@]} -eq ${#remaining_projects[@]} ]; then
            echo "Error: Circular dependency detected or unable to resolve dependencies: ${still_remaining[*]}" >&2
            exit 1
        fi
        remaining_projects=("${still_remaining[@]}")
    done

    for project in "${!version_bumps[@]}"; do
        echo "$project:${version_bumps[$project]}"
    done
}

declare -A previous_versions
declare -A new_versions
declare -A submodule_versions
release_version=""

sync_submodule_updates() {
    local project_path package_id version

    while IFS= read -r project_path; do
        [[ "$project_path" == submodules/* ]] || continue

        package_id=$(get_project_package_id "$project_path")
        version=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$project_path")
        submodule_versions["$package_id"]="$version"

        if [ "$version" == "$(get_current_version "$package_id")" ]; then
            DIRECT_UPDATES=$(grep -v "^$package_id:" <<< "$DIRECT_UPDATES" || true)
        elif ! grep -q "^$package_id:" <<< "$DIRECT_UPDATES"; then
            echo "Error: No unreleased changes found for $package_id v$version in $CHANGELOGS_DIRECTORY"
            exit 1
        fi
    done <<< "$(get_all_projects)"
}

get_unreleased_updates() {
    awk -v placeholder="$NO_UNRELEASED_CHANGES" '
        FNR == 1 { package = FILENAME; gsub(/.*\/|\.changelog\.md$/, "", package) }
        /^## \[|^\[Unreleased\]:/ { unreleased = /^## \[Unreleased\]/; next }
        !unreleased || !NF || $0 == placeholder { next }
        /^### Breaking Changes/ { changes[package] = "breaking" }
        /^### Added/ && changes[package] != "breaking" { changes[package] = "feature" }
        !changes[package] { changes[package] = "fix" }
        END { for (package in changes) print package ":" changes[package] }
    ' "$CHANGELOGS_DIRECTORY"/*.changelog.md
}

update_changelogs() {
    local project_path package_id dependency_id entries url tag changelog_path updated_changelog

    while IFS= read -r project_path; do
        package_id=$(get_project_package_id "$project_path")
        [ -n "${new_versions[$package_id]}" ] || continue

        entries=""
        for dependency_id in $(get_project_dependencies "$project_path"); do
            if [ -n "${new_versions[$dependency_id]}" ]; then
                entries+="${entries:+\\n}- Updated \`$dependency_id\` from v${previous_versions[$dependency_id]} to v${new_versions[$dependency_id]}."
            fi
        done

        url="$REPOSITORY_URL"
        tag="v$release_version"
        if [[ "$project_path" == submodules/* ]]; then
            url="$SUBMODULE_REPOSITORY_URL"
            tag="v${new_versions[$package_id]}"
        fi

        changelog_path="$CHANGELOGS_DIRECTORY/$package_id.changelog.md"
        updated_changelog=$(awk -v version="v${new_versions[$package_id]}" -v tag="$tag" -v date="$(date +%F)" \
            -v entries="$entries" -v placeholder="$NO_UNRELEASED_CHANGES" -v url="$url" '
            /^## \[Unreleased\]/ { print $0 "\n\n" placeholder "\n\n## [" version "] - " date; next }
            $0 == placeholder { print "### Changed\n\n" entries; entries = ""; next }
            entries && /^### Changed/ { print $0 "\n\n" entries; entries = ""; getline; next }
            entries && /^(### Fixed|## \[v|\[Unreleased\]:)/ { print "### Changed\n\n" entries "\n"; entries = "" }
            /^\[Unreleased\]:/ { print "[Unreleased]: " url "/compare/" tag "...HEAD\n[" version "]: " url "/releases/tag/" tag; next }
            { print }
        ' "$changelog_path")
        printf '%s\n' "$updated_changelog" > "$changelog_path"
    done <<< "$(get_versioned_projects)"
}

update_versions_recursive() {
    echo "=== Determining all version bumps ==="

    preload_all_dependencies

    local bump_list
    bump_list=$(determine_version_bumps)

    echo ""
    load_published_versions

    echo ""
    echo "=== Applying version updates ==="

    while IFS= read -r line; do
        if [ -n "$line" ]; then
            IFS=':' read -ra PARTS <<< "$line"
            local package_id="${PARTS[0]}"
            local change_type="${PARTS[1]}"

            local current_version new_version
            current_version=$(get_current_version "$package_id") || exit 1
            new_version="${submodule_versions[$package_id]}"
            if [ -z "$new_version" ]; then
                new_version=$(increment_version "$current_version" "$change_type") || exit 1
                new_version=$(find_available_version "$new_version")
            fi

            update_version_in_props "$package_id" "$new_version"
            previous_versions["$package_id"]="$current_version"
            new_versions["$package_id"]="$new_version"
            if [ "$package_id" != "$EXTENSION_PACKAGE_ID" ]; then
                release_version=$(printf '%s\n' "$release_version" "$new_version" | sort -V | tail -n1)
            fi
        fi
    done <<< "$bump_list"
    release_version="${release_version:-${new_versions[$EXTENSION_PACKAGE_ID]}}"

    update_changelogs
}

if [ "$*" == "--skip-published-check" ]; then
    SKIP_PUBLISHED_CHECK=true
elif [ $# -gt 0 ]; then
    echo "Usage: $0 [--skip-published-check]"
    echo ""
    echo "Options:"
    echo "  --skip-published-check  Do not query NuGet.org and the Visual Studio Marketplace for"
    echo "                          already-published versions. Only use offline; risks assigning"
    echo "                          a version that was already published by another package or the"
    echo "                          extension (breaks release tagging)."
    exit 1
fi

DIRECT_UPDATES=$(get_unreleased_updates)
sync_submodule_updates
if [ -z "$DIRECT_UPDATES" ]; then
    echo "Error: No unreleased changes found in $CHANGELOGS_DIRECTORY"
    exit 1
fi

echo "=== War3Net Version Update Script ==="
echo "Processing updates:"
echo "$DIRECT_UPDATES"

update_versions_recursive
update_extension_version

echo ""
echo "=== Version Update Complete ==="
echo "All version updates have been applied to Directory.Packages.props, the changelogs, and the VS Code extension"