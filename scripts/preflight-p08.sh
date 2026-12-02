#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
for tool in git dotnet node copilot; do
  command -v "$tool" >/dev/null || { echo "P08 PREFLIGHT FAIL: missing $tool" >&2; exit 1; }
done
git branch --show-current
git status --short
dotnet --version
node --version
copilot --version
for file in Insurance.slnx scripts/sql.sh database/validation/p04-characterization.sql scripts/validate-p08-json.mjs; do
  test -f "$file" || { echo "P08 PREFLIGHT FAIL: missing $file" >&2; exit 1; }
done
for file in scripts/validate-project.sh data/examples/claims-demo.json database/validation/p08-intentionally-missing.sql; do
  if [[ -e "$file" || -L "$file" ]]; then
    echo "P08 PREFLIGHT FAIL: unexpected existing path $file; preserve your work and consult instructor" >&2
    exit 1
  fi
done
node --check scripts/validate-p08-json.mjs
dotnet run --project tools/Insurance.DbTool --no-build -- check
echo "P08 PREFLIGHT PASS (initial files and Oracle; CLI identity/permissions checked separately)"
