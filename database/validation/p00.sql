SELECT id, policy_number, status FROM policies ORDER BY id
-- @statement
SELECT id, policy_id, amount FROM claims ORDER BY id
-- @statement
SELECT pkg_claims.total_amount(101) AS total_policy_101, (SELECT SUM(amount) FROM claims) AS total_all FROM dual
-- @statement
SELECT object_name, object_type, status FROM user_objects WHERE object_name = 'PKG_CLAIMS' ORDER BY object_type
-- @statement
DECLARE
  v_count NUMBER;
  v_total NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_count FROM policies;
  IF v_count <> 4 THEN RAISE_APPLICATION_ERROR(-20001, 'P00 expected four policies'); END IF;
  SELECT COUNT(*), SUM(amount) INTO v_count, v_total FROM claims;
  IF v_count <> 3 OR NVL(v_total, -1) <> 1750 THEN RAISE_APPLICATION_ERROR(-20002, 'P00 expected three claims totaling 1750'); END IF;
  IF NVL(pkg_claims.total_amount(101), -1) <> 1500 THEN RAISE_APPLICATION_ERROR(-20003, 'P00 expected policy 101 total 1500'); END IF;
  SELECT COUNT(*) INTO v_count FROM user_objects WHERE object_name = 'PKG_CLAIMS' AND object_type IN ('PACKAGE','PACKAGE BODY') AND status = 'VALID';
  IF v_count <> 2 THEN RAISE_APPLICATION_ERROR(-20004, 'P00 expected valid package and body'); END IF;
END;
