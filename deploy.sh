#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"

TCA_DIR="${TCA_DIR:-/mnt/arrakis/SteamLibrary/steamapps/common/TinyCombatArena}"
export PATH="$HOME/.dotnet:$PATH"

dotnet build -c Release

install -Dm644 \
    "bin/Release/net472/dynamic-time.dll" \
    "$TCA_DIR/BepInEx/plugins/dynamic-time.dll"

echo "Deployed to $TCA_DIR/BepInEx/plugins/dynamic-time.dll"
