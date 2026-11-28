CREATE OR REPLACE PACKAGE pkg_claims AS
  FUNCTION total_amount(p_policy_id IN NUMBER) RETURN NUMBER;
END pkg_claims;
-- @statement
CREATE OR REPLACE PACKAGE BODY pkg_claims AS
  FUNCTION total_amount(p_policy_id IN NUMBER) RETURN NUMBER IS
    v_total NUMBER;
  BEGIN
    SELECT NVL(SUM(amount), 0) INTO v_total FROM claims WHERE policy_id = p_policy_id;
    RETURN v_total;
  END total_amount;
END pkg_claims;
