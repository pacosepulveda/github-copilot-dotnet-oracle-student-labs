// P05 real HTTP/Oracle validation. Node.js 22; requires a successful build.
import assert from "node:assert/strict";
import { spawn, execFileSync } from "node:child_process";
import { randomUUID } from "node:crypto";
import { createServer } from "node:net";
import { mkdtempSync, writeFileSync, rmSync, openSync, closeSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import { setTimeout as sleep } from "node:timers/promises";

const mode = process.argv[2];
if (process.argv.length !== 3 || !["--expect-bug", "--expect-fixed"].includes(mode)) {
  console.error("Usage: node scripts/validate-p05.mjs --expect-bug|--expect-fixed");
  process.exit(2);
}
const fixed = mode === "--expect-fixed";
const root = fileURLToPath(new URL("../", import.meta.url));
const base = "http://127.0.0.1:18085";
const marker = "P05-VERIFY-" + randomUUID().replaceAll("-", "");
const probe = createServer();
await new Promise((resolve, reject) => {
  probe.once("error", reject);
  probe.listen(18085, "127.0.0.1", () => probe.close(resolve));
});
console.log("P05 marker:", marker);
const temp = mkdtempSync(join(tmpdir(), "p05-"));
let child, attempted = false, logFd, failed = false;
let interrupted = false;
const interrupt = () => { interrupted = true; };
process.on("SIGINT", interrupt);
process.on("SIGTERM", interrupt);
function checkInterrupt() {
  if (interrupted) throw new Error("P05 validation interrupted");
}
function run(file, args) {
  execFileSync(file, args, { cwd: root, stdio: "inherit" });
}
async function http(path, payload) {
  const response = await fetch(base + path, {
    ...(payload === undefined ? {} : {
      method: "POST", headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    }),
    signal: AbortSignal.timeout(8000)
  });
  return { status: response.status, headers: response.headers, body: await response.text() };
}
try {
  logFd = openSync(join(temp, "api.log"), "w");
  child = spawn("dotnet", ["run", "--project", "src/Insurance.Api", "--no-build",
    "--no-launch-profile", "--", "--urls", base], {
    cwd: root, detached: true, stdio: ["ignore", logFd, logFd]
  });
  let spawnError;
  child.on("error", error => { spawnError = error; });
  let ready = false;
  const deadline = Date.now() + 45000;
  while (Date.now() < deadline) {
    checkInterrupt();
    if (spawnError) throw spawnError;
    assert.equal(child.exitCode, null, "P05 API exited before readiness");
    assert.equal(child.signalCode, null, "P05 API terminated before readiness");
    try {
      const health = await http("/health");
      if (health.status === 200 && JSON.parse(health.body).database === "oracle") {
        ready = true; break;
      }
    } catch {}
    await sleep(1000);
  }
  assert.ok(ready, "P05 API/Oracle readiness timeout");
  checkInterrupt();
  assert.equal(child.exitCode, null, "P05 API exited");
  assert.equal(child.signalCode, null, "P05 API terminated");
  attempted = true;
  const result = await http("/claims", { policyId: 102,
    incidentDate: "2026-06-30T15:30:00", amount: 10, description: marker });
  const expected = fixed ? 201 : 400;
  console.log(`P05 HTTP boundary: expected ${expected}, observed ${result.status}`);
  assert.equal(result.status, expected);
  let predicate = "";
  if (fixed) {
    const claim = JSON.parse(result.body);
    assert.ok(Number.isSafeInteger(claim.id) && claim.id > 0, "Invalid claim id");
    assert.equal(claim.policyId, 102);
    assert.equal(claim.amount, 10);
    assert.equal(claim.status, "OPEN");
    assert.equal(claim.description, marker);
    assert.equal(String(claim.incidentDate).slice(0, 10), "2026-06-30");
    assert.equal(result.headers.get("location"), "/claims/" + claim.id);
    const read = await http("/claims/" + claim.id);
    assert.equal(read.status, 200);
    assert.equal(JSON.parse(read.body).description, marker);
    predicate = ` AND id = ${claim.id} AND amount = 10 AND status = 'OPEN' AND incident_date = DATE '2026-06-30'`;
  }
  checkInterrupt();
  const sql = join(temp, "persistence.sql");
  writeFileSync(sql, `DECLARE
  v_count NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_count FROM claims
    WHERE policy_id = 102 AND description = '${marker}'${predicate};
  IF v_count <> ${fixed ? 1 : 0} THEN
    RAISE_APPLICATION_ERROR(-20054, 'P05 unexpected persisted claim count');
  END IF;
END;
-- @statement
SELECT 'P05 real database persistence assertion' test_name, 'PASS' result FROM dual
`);
  run("dotnet", ["run", "--project", "tools/Insurance.DbTool", "--no-build", "--", "sql", sql]);
} catch (error) {
  failed = true;
  console.error("P05 FAIL:", error.message);
} finally {
  if (child?.pid) {
    const signalGroup = signal => {
      try { process.kill(-child.pid, signal); }
      catch (error) { if (error.code !== "ESRCH") throw error; }
    };
    try {
      signalGroup("SIGTERM");
      for (let i = 0; i < 20 && child.exitCode === null && child.signalCode === null; i++) await sleep(250);
      signalGroup("SIGKILL");
    } catch (error) { failed = true; console.error("P05 API cleanup failed:", error.message); }
  }
  if (attempted) {
    try { run("bash", ["scripts/reset-p05.sh", marker]); }
    catch (error) { failed = true; console.error("P05 cleanup failed; retain marker:", marker); }
  }
  if (logFd !== undefined) closeSync(logFd);
  rmSync(temp, { recursive: true, force: true });
  process.off("SIGINT", interrupt);
  process.off("SIGTERM", interrupt);
}
if (failed || interrupted) process.exitCode = 1;
else console.log("P05 HTTP/Oracle PASS (" + (fixed ? "fixed contract verified" : "intentional defect reproduced") + ")");
