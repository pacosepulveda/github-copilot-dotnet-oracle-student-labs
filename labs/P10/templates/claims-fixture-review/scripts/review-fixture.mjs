import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';

// Standalone, read-only validator for the fictional P08 fixture.
// Run from the repository root. No network, dependencies, SQL or writes.
const args = process.argv.slice(2);
const negative = args.length === 1 && args[0] === '--negative-demo';
if (args.length !== 0 && !negative) {
  console.error('Uso: node review-fixture.mjs [--negative-demo]');
  process.exitCode = 2;
} else {
  const fields = ['amount', 'description', 'id', 'incidentDate', 'policyId', 'reportedAt', 'status'];
  const allowedIds = new Set([980801, 980802, 980803]);
  const statuses = new Set(['OPEN', 'IN_REVIEW', 'APPROVED', 'REJECTED']);
  const end = new Map([[101, '2026-12-31'], [102, '2026-06-30'], [104, '2026-12-31']]);
  class ContractError extends Error {}
  const requireThat = (ok, msg) => { if (!ok) throw new ContractError(msg); };
  function validDate(s) {
    if (typeof s !== 'string' || !/^\d{4}-\d{2}-\d{2}$/.test(s)) return false;
    const date = new Date(`${s}T00:00:00Z`);
    return Number.isFinite(date.getTime()) && date.toISOString().slice(0, 10) === s;
  }
  function validate(claims) {
    requireThat(Array.isArray(claims) && claims.length === 3, 'se esperan exactamente tres objetos');
    const ids = new Set(allowedIds);
    for (const [i, claim] of claims.entries()) {
      const label = `registro ${i + 1}: `;
      requireThat(claim && typeof claim === 'object' && !Array.isArray(claim), label + 'objeto inválido');
      requireThat(Object.keys(claim).sort().join(',') === fields.join(','), label + 'campos incorrectos');
      requireThat(ids.delete(claim.id), label + 'ID reservado inválido o duplicado');
      requireThat(end.has(claim.policyId), label + 'póliza activa no permitida');
      requireThat(validDate(claim.incidentDate) && validDate(claim.reportedAt), label + 'fecha ISO inválida');
      requireThat(claim.incidentDate >= '2026-01-01' && claim.incidentDate <= end.get(claim.policyId), label + 'incidente fuera de cobertura');
      requireThat(claim.reportedAt >= claim.incidentDate, label + 'comunicación anterior al incidente');
      const a = claim.amount;
      requireThat(typeof a === 'number' && Number.isFinite(a) && a > 0 && /^\d+(?:\.\d{1,2})?$/.test(String(a)) && Number.isSafeInteger(Math.round(a * 100)), label + 'importe inválido');
      requireThat(statuses.has(claim.status), label + 'estado inválido');
      requireThat(typeof claim.description === 'string' && claim.description.trim().length > 0 && [...claim.description].length <= 200, label + 'descripción inválida');
    }
  }
  try {
    const claims = JSON.parse(readFileSync(resolve('data/examples/claims-demo.json'), 'utf8'));
    // Check the real fixture first; only simulate failure with a valid baseline.
    validate(claims);
    if (negative) {
      const copy = claims.map(claim => ({ ...claim }));
      copy[0].reportedAt = '2025-12-31';
      console.log('Modo negativo: se cambia solo la fecha de una copia en memoria.');
      validate(copy);
      throw new ContractError('el control negativo no produjo el rechazo esperado');
    }
    console.log('SKILL FIXTURE PASS: contrato sintético correcto; revisión humana de privacidad pendiente.');
  } catch (error) {
    // Never print file content, parser snippets, or untrusted values.
    const reason = error instanceof ContractError ? error.message : error instanceof SyntaxError ? 'JSON inválido' : 'no se pudo leer o validar el archivo fijo';
    console.error(`SKILL FIXTURE FAIL: ${reason}`);
    process.exitCode = 1;
  }
}
