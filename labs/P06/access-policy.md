# P06 — Security contract for the fictional lab

Only run in the isolated P06Lab environment on loopback port 18086. Never forward the port. The header X-Lab-Identity simulates an already established identity; it is not authentication or production security.

GET /lab/p06/policies/{policyId}/claims

- Exactly one recognized identity (CUSTOMER-A or CUSTOMER-B) is required; absent, unknown or multiple identities return HTTP 401.
- Identity must match the policy CustomerRef before claims are queried. A missing or foreign policy returns 404.
- Own policy: 200, including an empty array when no claims match.
- Optional status: trim and normalize uppercase; allow only OPEN, IN_REVIEW, APPROVED, REJECTED. Supplied invalid/empty values return 400 on an authorized policy.
- Optional search: literal case-sensitive substring of the description. An apostrophe is ordinary input, not a SQL instruction. Keep all user values bound as Oracle parameters; preserve AND semantics.
- Return only id, policyId, incidentDate, amount, status. Do not return description or reportedAt. Do not change the existing P00–P05 contracts.
- Public errors remain generic; logs contain no credentials, input text or personal data. Do not suppress PL/SQL errors.
- ExampleToken is a fictional, nonfunctional configuration marker; it must be supplied externally after correction, never as a versioned value. Do not use any real credentials.

Existing synthetic fixtures: CUSTOMER-A owns 101 and 103; CUSTOMER-B owns 102 and 104. Claims 1001 and 1002 belong to 101; claim 1003 belongs to 102. No schema changes, data resets or writes are required.
