// P06 isolated read-only HTTP/Oracle contract check. Node.js 22; build first.
// Never forward port 18086 or use real data.
import assert from "node:assert/strict";
import { spawn } from "node:child_process";
import { createServer } from "node:net";
import { existsSync, readFileSync } from "node:fs";
import { fileURLToPath } from "node:url";
import { join } from "node:path";
import { setTimeout as sleep } from "node:timers/promises";

const mode = process.argv[2];
if (process.argv.length !== 3 || !["--expect-vulnerable", "--expect-fixed"].includes(mode)) {
  console.error("Usage: node scripts/validate-p06.mjs --expect-vulnerable|--expect-fixed");
  process.exit(2);
}
const fixed = mode === "--expect-fixed";
const root = fileURLToPath(new URL("../", import.meta.url));
const configPath = join(root, "src/Insurance.Api/appsettings.P06Lab.json");
const config = existsSync(configPath) ? JSON.parse(readFileSync(configPath, "utf8")) : {};
const base = "http://127.0.0.1:18086";
const fields = ["id", "policyId", "incidentDate", "amount", "status"];
const expectedFields = (fixed ? fields : [...fields, "description", "reportedAt"]).sort();
function check(label, actual, expected) {
  assert.deepEqual(actual, expected, label);
  console.log("PASS " + label + ": " + actual);
}
check("versioned configuration marker present", Boolean(config.P06Lab?.ExampleToken), !fixed);
const probe = createServer();
await new Promise((resolve, reject) => {
  probe.once("error", reject);
  probe.listen(18086, "127.0.0.1", () => probe.close(resolve));
});
const env = { ...process.env, DOTNET_ENVIRONMENT: "P06Lab",
  ASPNETCORE_ENVIRONMENT: "P06Lab", P06_LAB_ENABLED: "1" };
delete env.P06Lab__ExampleToken;
if (fixed) env.P06Lab__ExampleToken = "P06-EXTERNAL-DEMO-MARKER";
const child = spawn("dotnet", ["run", "--project", "src/Insurance.Api", "--no-build",
  "--no-launch-profile"], { cwd: root, env, detached: true, stdio: "ignore" });
let spawnError, interrupted = false, failed = false;
child.on("error", error => { spawnError = error; });
const interrupt = () => { interrupted = true; };
process.on("SIGINT", interrupt);
process.on("SIGTERM", interrupt);
function checkProcess() {
  if (interrupted) throw new Error("Interrupted");
  if (spawnError) throw spawnError;
  assert.equal(child.exitCode, null, "P06Lab API exited");
  assert.equal(child.signalCode, null, "P06Lab API terminated");
}
async function http(path, identity, params) {
  checkProcess();
  const url = new URL(path, base);
  if (params) url.search = new URLSearchParams(params).toString();
  const response = await fetch(url, {
    headers: identity === undefined ? {} : { "X-Lab-Identity": identity },
    signal: AbortSignal.timeout(10000)
  });
  const raw = await response.text();
  let body = null;
  try { if (raw) body = JSON.parse(raw); } catch {}
  return [response.status, body];
}
const route = id => "/lab/p06/policies/" + id + "/claims";
try {
  let ready = false;
  const deadline = Date.now() + 60000;
  while (Date.now() < deadline) {
    checkProcess();
    try {
      const [code, body] = await http("/health");
      if (code === 200 && body?.status === "healthy" && body.database === "oracle" && body.mode === "P06Lab") {
        ready = true; break;
      }
    } catch {}
    await sleep(1000);
  }
  assert.ok(ready, "P06Lab API/Oracle health not ready");
  console.log("PASS isolated P06Lab health");
  check("legacy route absent in lab mode", (await http("/claims"))[0], 404);
  const [aCode, own] = await http(route(101), "CUSTOMER-A");
  check("A own policy", aCode, 200);
  assert.ok(Array.isArray(own) && [1001, 1002].every(id => own.some(row => row.id === id)));
  assert.ok(own.every(row => row.policyId === 101));
  for (const row of own) assert.deepEqual(Object.keys(row).sort(), expectedFields);
  console.log("PASS response field contract for selected checkpoint");
  const [bCode, ownB] = await http(route(102), "CUSTOMER-B");
  check("B own policy", bCode, 200);
  assert.ok(Array.isArray(ownB) && ownB.some(row => row.id === 1003));
  const [foreignCode, foreign] = await http(route(102), "CUSTOMER-A");
  check("A foreign policy", foreignCode, fixed ? 404 : 200);
  if (!fixed) assert.ok(Array.isArray(foreign) && foreign.some(row => row.id === 1003));
  check("B foreign policy", (await http(route(101), "CUSTOMER-B"))[0], fixed ? 404 : 200);
  check("missing policy", (await http(route(999999), "CUSTOMER-A"))[0], 404);
  check("missing identity", (await http(route(101)))[0], 401);
  check("unknown identity", (await http(route(101), "UNKNOWN"))[0], 401);
  const [filterCode, filtered] = await http(route(101), "CUSTOMER-A",
    { status: " open ", search: "Synthetic claim A" });
  check("valid combined filters", filterCode, 200);
  assert.ok(Array.isArray(filtered) && filtered.some(row => row.id === 1001)
    && filtered.every(row => row.status === "OPEN" && row.policyId === 101));
  const [invalidCode, invalid] = await http(route(101), "CUSTOMER-A", { status: "ACTIVE" });
  check("invalid status on own policy", invalidCode, fixed ? 400 : 200);
  if (!fixed) assert.deepEqual(invalid, []);
  const [quotedCode, quoted] = await http(route(101), "CUSTOMER-A",
    { search: "P06 text's apostrophe" });
  check("literal apostrophe", quotedCode, fixed ? 200 : 500);
  if (fixed) assert.deepEqual(quoted, []);
  else assert.equal(quoted?.detail, "An unexpected error occurred while processing the query.");
} catch (error) {
  failed = true;
  console.error("P06 FAIL:", error.message);
} finally {
  if (child.pid) {
    const signalGroup = signal => {
      try { process.kill(-child.pid, signal); }
      catch (error) { if (error.code !== "ESRCH") throw error; }
    };
    try {
      signalGroup("SIGTERM");
      for (let i = 0; i < 20 && child.exitCode === null && child.signalCode === null; i++) await sleep(250);
      signalGroup("SIGKILL");
    } catch (error) { failed = true; console.error("P06 API cleanup failed:", error.message); }
  }
  process.off("SIGINT", interrupt);
  process.off("SIGTERM", interrupt);
}
if (failed || interrupted) process.exitCode = 1;
else console.log("P06 HTTP/Oracle PASS (" + (fixed ? "corrected contract" : "intentional defects reproduced") + ")");
