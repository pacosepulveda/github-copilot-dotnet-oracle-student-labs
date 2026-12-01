DECLARE
  v_valid_objects NUMBER;
  v_claim_count NUMBER;
  v_total_amount NUMBER;
BEGIN
  SELECT COUNT(*)
  INTO v_valid_objects
  FROM user_objects
  WHERE object_name = 'PKG_CLAIMS'
    AND object_type IN ('PACKAGE', 'PACKAGE BODY')
    AND status = 'VALID';

  IF v_valid_objects <> 2 THEN
    RAISE_APPLICATION_ERROR(-20041, 'P04 FAIL: PKG_CLAIMS is not valid');
  END IF;

  pkg_claims.summarize_claim_window(
    101, DATE '2026-03-01', DATE '2026-04-01',
    v_claim_count, v_total_amount);
  IF v_claim_count IS NULL OR v_total_amount IS NULL
     OR v_claim_count <> 2 OR v_total_amount <> 1500 THEN
    RAISE_APPLICATION_ERROR(-20042, 'P04 FAIL: policy 101 date-window summary mismatch');
  END IF;

  pkg_claims.summarize_claim_window(
    104, DATE '2026-01-01', DATE '2026-12-31',
    v_claim_count, v_total_amount);
  IF v_claim_count IS NULL OR v_total_amount IS NULL
     OR v_claim_count <> 0 OR v_total_amount <> 0 THEN
    RAISE_APPLICATION_ERROR(-20043, 'P04 FAIL: no-match summary must be zero');
  END IF;

  pkg_claims.summarize_claim_window(
    NULL, DATE '2026-01-01', DATE '2026-12-31',
    v_claim_count, v_total_amount);
  IF v_claim_count IS NULL OR v_total_amount IS NULL
     OR v_claim_count <> 0 OR v_total_amount <> 0 THEN
    RAISE_APPLICATION_ERROR(-20044, 'P04 FAIL: NULL policy id must match no claims');
  END IF;

  pkg_claims.summarize_claim_window(
    101, NULL, DATE '2026-12-31',
    v_claim_count, v_total_amount);
  IF v_claim_count IS NULL OR v_total_amount IS NULL
     OR v_claim_count <> 0 OR v_total_amount <> 0 THEN
    RAISE_APPLICATION_ERROR(-20045, 'P04 FAIL: NULL start date must match no claims');
  END IF;

  pkg_claims.summarize_claim_window(
    101, DATE '2026-01-01', NULL,
    v_claim_count, v_total_amount);
  IF v_claim_count IS NULL OR v_total_amount IS NULL
     OR v_claim_count <> 0 OR v_total_amount <> 0 THEN
    RAISE_APPLICATION_ERROR(-20046, 'P04 FAIL: NULL end date must match no claims');
  END IF;

  pkg_claims.summarize_claim_window(
    101, DATE '2026-04-01', DATE '2026-03-01',
    v_claim_count, v_total_amount);
  IF v_claim_count IS NULL OR v_total_amount IS NULL
     OR v_claim_count <> 0 OR v_total_amount <> 0 THEN
    RAISE_APPLICATION_ERROR(-20047, 'P04 FAIL: reversed date range must match no claims');
  END IF;
END;
-- @statement
SELECT 'P04 package and procedure assertions' test_name, 'PASS' result FROM dual
-- @statement
SELECT 'Policy 101, inclusive 2026-03-01 through 2026-04-01' test_name,
       COUNT(*) claim_count,
       NVL(SUM(amount), 0) total_amount,
       CASE
         WHEN COUNT(*) = 2 AND NVL(SUM(amount), 0) = 1500 THEN 'PASS'
         ELSE 'FAIL'
       END result
FROM claims
WHERE policy_id = 101
  AND incident_date >= DATE '2026-03-01'
  AND incident_date < DATE '2026-04-02'