#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet --version
git --version
node --version
df -h .
dotnet run --project tools/Insurance.DbTool -- check
if command -v copilot >/dev/null; then copilot --version; else echo "Copilot CLI not installed yet; run bash scripts/install-cli.sh before P08."; fi
