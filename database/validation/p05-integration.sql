DECLARE
  v_count NUMBER;
  v_total NUMBER;
  v_expected_count NUMBER;
  v_expected_total NUMBER;
  v_seed NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_seed FROM claims
  WHERE id = 1003 AND policy_id = 102
    AND incident_date = DATE '2026-06-30' AND amount = 250;
  IF v_seed <> 1 THEN
    RAISE_APPLICATION_ERROR(-20051, 'P05 FAIL: expected seed claim 1003 missing or changed');
  END IF;

  SELECT COUNT(*), NVL(SUM(amount), 0)
    INTO v_expected_count, v_expected_total
    FROM claims
    WHERE policy_id = 102 AND TRUNC(incident_date) = DATE '2026-06-30';

  pkg_claims.summarize_claim_window(
    102, DATE '2026-06-30', DATE '2026-06-30', v_count, v_total);

  IF v_count IS NULL OR v_total IS NULL
     OR v_count <> v_expected_count OR v_total <> v_expected_total THEN
    RAISE_APPLICATION_ERROR(-20052, 'P05 FAIL: real package differs from independent SQL');
  END IF;
END;
-- @statement
SELECT 'P05 real PL/SQL inclusive date window' test_name, 'PASS' result FROM dual
-- @statement
SELECT COUNT(*) claim_count, NVL(SUM(amount), 0) total_amount
FROM claims WHERE policy_id = 102 AND TRUNC(incident_date) = DATE '2026-06-30'
