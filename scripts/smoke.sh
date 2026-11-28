#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
# Dedicated loopback port: do not accidentally test a previously running API.
base=http://127.0.0.1:18080
node -e 'const s=require("node:net").createServer(); s.on("error",()=>{console.error("Smoke port 18080 busy; stop its owner first.");process.exitCode=1}); s.listen(18080,"127.0.0.1",()=>s.close());'
dotnet build Insurance.slnx
dotnet test tests/Insurance.Tests --no-build
dotnet run --project tools/Insurance.DbTool --no-build -- check
log="$(mktemp)"
dotnet src/Insurance.Api/bin/Debug/net10.0/Insurance.Api.dll --urls "$base" >"$log" 2>&1 &
pid=$!
cleanup() { kill "$pid" 2>/dev/null || true; wait "$pid" 2>/dev/null || true; rm -f "$log"; }
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM
ready=0
for i in {1..45}; do
  if ! kill -0 "$pid" 2>/dev/null; then echo "Smoke FAIL: API exited; reproduce startup locally."; exit 1; fi
  if curl -fsS --max-time 3 "$base/health" >/dev/null 2>&1; then ready=1; break; fi
  sleep 2
done
if [[ "$ready" != 1 ]]; then echo "Smoke FAIL: API not ready; check Oracle and startup locally."; exit 1; fi
kill -0 "$pid"
assert_json() {
  local path="$1"
  curl -fsS --max-time 10 "$base$path" | node -e '
    const a=require("node:assert/strict");
    const j=JSON.parse(require("node:fs").readFileSync(0,"utf8"));
    const path=process.argv[1];
    const checks={
      "/health":()=>j.status==="healthy" && j.database==="oracle",
      "/policies/101":()=>j.id===101 && j.number==="POL-101",
      "/claims/1001":()=>j.id===1001 && j.policyId===101 && j.amount===500,
      "/claims":()=>Array.isArray(j) && [1001,1002,1003].every(id=>j.some(c=>c.id===id)),
      "/openapi/v1.json":()=>j.openapi && j.paths["/claims"] && j.paths["/claims/{id}"] && j.paths["/policies/{id}"]
    };
    a.ok(checks[path](), "Unexpected response: "+path);
  ' "$path"
}
assert_json /health
assert_json /policies/101
assert_json /claims/1001
assert_json /claims
test "$(curl -sS --max-time 10 -o /dev/null -w '%{http_code}' "$base/claims/999999")" = 404
assert_json /openapi/v1.json
kill -0 "$pid"
echo "Smoke PASS: Oracle, tests, HTTP, OpenAPI and 404."
