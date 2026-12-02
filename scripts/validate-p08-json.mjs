import { readFileSync } from 'node:fs';

const fields = ['amount', 'description', 'id', 'incidentDate', 'policyId', 'reportedAt', 'status'];
const ids = new Set([980801, 980802, 980803]);
const statuses = new Set(['OPEN', 'IN_REVIEW', 'APPROVED', 'REJECTED']);
const coverageEnd = new Map([[101, '2026-12-31'], [102, '2026-06-30'], [104, '2026-12-31']]);

function requireThat(condition, message) {
  if (!condition) throw new Error(message);
}
function validDate(value) {
  if (typeof value !== 'string' || !/^\d{4}-\d{2}-\d{2}$/.test(value)) return false;
  const date = new Date(value + 'T00:00:00Z');
  return Number.isFinite(date.getTime()) && date.toISOString().slice(0, 10) === value;
}
try {
  const file = new URL('../data/examples/claims-demo.json', import.meta.url);
  const claims = JSON.parse(readFileSync(file, 'utf8'));
  requireThat(Array.isArray(claims) && claims.length === 3, 'expected array of three claims');
  for (const [i, claim] of claims.entries()) {
    const label = 'claim ' + (i + 1) + ': ';
    requireThat(claim && typeof claim === 'object' && !Array.isArray(claim), label + 'expected object');
    requireThat(Object.keys(claim).sort().join(',') === fields.join(','), label + 'unexpected or missing fields');
    requireThat(ids.delete(claim.id), label + 'invalid or duplicate reserved id');
    requireThat(coverageEnd.has(claim.policyId), label + 'invalid active policy');
    requireThat(validDate(claim.incidentDate) && validDate(claim.reportedAt), label + 'invalid ISO date');
    requireThat(claim.incidentDate >= '2026-01-01' && claim.incidentDate <= coverageEnd.get(claim.policyId), label + 'incident outside coverage');
    requireThat(claim.reportedAt >= claim.incidentDate, label + 'reported before incident');
    const amount = claim.amount;
    const cents = amount * 100;
    requireThat(typeof amount === 'number' && Number.isFinite(amount) && amount > 0 && Number.isSafeInteger(Math.round(cents)) && /^\d+(?:\.\d{1,2})?$/.test(String(amount)), label + 'invalid decimal amount');
    requireThat(statuses.has(claim.status), label + 'invalid status');
    requireThat(typeof claim.description === 'string' && claim.description.trim().length > 0 && [...claim.description].length <= 200, label + 'invalid description');
  }
  console.log('P08 JSON PASS: three synthetic claims; manual PII/secret review still required.');
} catch (error) {
  // Avoid printing parser details or arbitrary values from the input.
  const reason = error instanceof SyntaxError ? 'invalid JSON syntax' : error.code === 'ENOENT' ? 'missing JSON file' : error.message;
  console.error('P08 JSON FAIL: ' + reason);
  process.exitCode = 1;
}
