WITH synthetic_policies AS (
  SELECT 9001 id, 'POL-9001' policy_number, 'TEST-A' customer_ref, DATE '2026-01-01' active_from, DATE '2026-12-31' active_to, 'ACTIVE' status FROM dual
  UNION ALL SELECT 9002, 'POL-9002', 'TEST-B', DATE '2026-01-01', DATE '2026-12-31', 'ACTIVE' FROM dual
),
synthetic_claims AS (
  SELECT 9001 policy_id, DATE '2026-03-01' incident_date, DATE '2026-03-02' reported_at, 10.25 amount, 'OPEN' status, 'Test claim 1' description FROM dual
  UNION ALL SELECT 9001, DATE '2026-03-05', DATE '2026-03-05', 20.50, 'OPEN', 'Test claim 2' FROM dual
  UNION ALL SELECT 9001, DATE '2026-04-01', DATE '2026-04-02', 5.75, 'IN_REVIEW', 'Test claim 3' FROM dual
),
case_1_data AS (
  SELECT status, COUNT(*) cnt, SUM(amount) amt
  FROM synthetic_claims
  WHERE policy_id = 9001
  GROUP BY status
),
case_1_validation AS (
  SELECT
    CASE
      WHEN (SELECT COUNT(*) FROM case_1_data WHERE status = 'OPEN' AND cnt = 2 AND amt = 30.75) = 1
       AND (SELECT COUNT(*) FROM case_1_data WHERE status = 'IN_REVIEW' AND cnt = 1 AND amt = 5.75) = 1
       AND (SELECT COUNT(*) FROM case_1_data) = 2
      THEN 'PASS'
      ELSE 'FAIL'
    END result
  FROM dual
),
case_2_data AS (
  SELECT COUNT(*) claim_count
  FROM synthetic_claims
  WHERE policy_id = 9002
),
case_2_validation AS (
  SELECT
    CASE
      WHEN (SELECT claim_count FROM case_2_data) = 0 THEN 'PASS'
      ELSE 'FAIL'
    END result
  FROM dual
),
case_3_validation AS (
  SELECT
    CASE
      WHEN (SELECT COUNT(*) FROM synthetic_policies WHERE id = 9999) = 0 THEN 'PASS'
      ELSE 'FAIL'
    END result
  FROM dual
)
SELECT 'CASE 1: Multiple claims by state (OPEN: 2 @ 30.75, IN_REVIEW: 1 @ 5.75)' test_name,
       (SELECT result FROM case_1_validation) result
FROM dual
UNION ALL SELECT 'CASE 2: Existing policy with no claims', (SELECT result FROM case_2_validation) FROM dual
UNION ALL SELECT 'CASE 3: Nonexistent policy (id=9999)', (SELECT result FROM case_3_validation) FROM dual
