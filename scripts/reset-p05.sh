#!/usr/bin/env bash
# Clean only a single explicitly identified synthetic P05 verification run.
set -euo pipefail
cd "$(dirname "$0")/.."
marker="${1:-}"
if [[ ! "$marker" =~ ^P05-VERIFY-[0-9a-f]{32}$ ]]; then
    echo "Usage: bash scripts/reset-p05.sh P05-VERIFY-<32 lowercase hex digits>" >&2
    exit 2
fi
tmp=$(mktemp)
trap 'rm -f "$tmp"' EXIT
cat > "$tmp" <<SQL
DECLARE
  v_remaining NUMBER;
BEGIN
  DELETE FROM claims WHERE policy_id = 102 AND description = '$marker';
  SELECT COUNT(*) INTO v_remaining FROM claims
    WHERE policy_id = 102 AND description = '$marker';
  IF v_remaining <> 0 THEN
    RAISE_APPLICATION_ERROR(-20053, 'P05 cleanup failed');
  END IF;
  COMMIT;
END;
SQL
dotnet run --project tools/Insurance.DbTool --no-build -- sql "$tmp"
echo "P05 cleanup PASS: $marker"
