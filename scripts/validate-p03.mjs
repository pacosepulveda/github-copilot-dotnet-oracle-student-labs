// P03: five HTTP checks against the reference seed. Node.js 22; no packages.
import assert from "node:assert/strict";
const base = process.argv[2] || "http://127.0.0.1:8080";
const cases = [
  [101, 2, 1500, { OPEN: 1, IN_REVIEW: 1 }],
  [102, 1, 250, { APPROVED: 1 }],
  [103, 0, 0, {}],
  [104, 0, 0, {}],
  [99999, null, null, null]
];
let passed = 0;
for (const [id, count, total, statuses] of cases) {
  try {
    const response = await fetch(`${base}/policies/${id}/claims/summary`, {
      signal: AbortSignal.timeout(5000)
    });
    const text = await response.text();
    if (count === null) {
      assert.equal(response.status, 404);
      assert.equal(text.trim(), "");
    } else {
      assert.equal(response.status, 200);
      const body = JSON.parse(text);
      assert.equal(body.policyId, id);
      assert.equal(body.claimCount, count);
      assert.equal(body.totalAmount, total);
      assert.deepEqual(body.byStatus, statuses);
    }
    console.log(`[PASS] Policy ${id}`);
    passed++;
  } catch (error) {
    console.error(`[FAIL] Policy ${id}: ${error.message}`);
  }
}
console.log(`Results: ${passed}/${cases.length} passed`);
process.exitCode = passed === cases.length ? 0 : 1;
