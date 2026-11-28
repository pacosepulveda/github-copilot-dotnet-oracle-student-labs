#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet restore Insurance.slnx
dotnet build Insurance.slnx --no-restore
dotnet test tests/Insurance.Tests --no-build
# CLI is deliberately separate: a transient npm failure should not block Oracle setup.
dotnet run --project tools/Insurance.DbTool --no-build -- init
echo "Bootstrap complete. Run bash scripts/smoke.sh to validate HTTP and Oracle."
