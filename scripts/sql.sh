#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
test "$#" -eq 1 || { echo "Usage: bash scripts/sql.sh database/validation/p00.sql"; exit 2; }
dotnet run --project tools/Insurance.DbTool -- sql "$1"
