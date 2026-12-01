CREATE OR REPLACE PACKAGE pkg_claims AS
-- Summarizes claims whose incident dates fall within an inclusive calendar-date range.
-- NULL policy or date inputs, and a start date later than the end date, match no claims.
-- Time components in the input dates are ignored. No matches return zero count and amount.
-- Policy status and coverage eligibility are not checked.
  PROCEDURE summarize_claim_window(
    p_policy_id IN NUMBER,
    p_from_date IN DATE,
    p_to_date IN DATE,
    p_claim_count OUT NUMBER,
    p_total_amount OUT NUMBER);
-- Function: pkg_claims.total_amount
-- Purpose: Calculates the total amount of all claims associated with a specified policy.
-- Parameter p_policy_id (NUMBER): The policy identifier to aggregate claims for.
--   Type corresponds to policies.id (NUMBER(12)).
-- Return Type: NUMBER
-- Behavior:
--   - Queries the claims table, summing the amount column for all rows where policy_id equals p_policy_id.
--   - If no matching claims exist, returns 0 (via NVL(SUM(...), 0)).
--     Aggregated queries without GROUP BY always return one row; absence of matching rows does not raise NO_DATA_FOUND.
--   - Does not validate whether p_policy_id exists in the policies table.
--   - Does not apply coverage rules, claim status filters, or incident date validation.
--   - Read-only operation; does not modify any data.
-- Error Handling:
--   - No explicit exception handling. Unhandled execution errors propagate to the caller.
  FUNCTION total_amount(p_policy_id IN NUMBER) RETURN NUMBER;
END pkg_claims;
-- @statement
CREATE OR REPLACE PACKAGE BODY pkg_claims AS
PROCEDURE summarize_claim_window(
  p_policy_id IN NUMBER,
  p_from_date IN DATE,
  p_to_date IN DATE,
  p_claim_count OUT NUMBER,
  p_total_amount OUT NUMBER) IS
BEGIN
  SELECT
    COUNT(CASE
      WHEN policy_id = p_policy_id
       AND incident_date >= TRUNC(p_from_date)
       AND incident_date < TRUNC(p_to_date) + 1
      THEN 1
    END),
    NVL(SUM(CASE
      WHEN policy_id = p_policy_id
       AND incident_date >= TRUNC(p_from_date)
       AND incident_date < TRUNC(p_to_date) + 1
      THEN amount
    END), 0)
  INTO p_claim_count, p_total_amount
  FROM claims;
END summarize_claim_window;
  FUNCTION total_amount(p_policy_id IN NUMBER) RETURN NUMBER IS
    v_total NUMBER;
  BEGIN
    SELECT NVL(SUM(amount), 0) INTO v_total FROM claims WHERE policy_id = p_policy_id;
    RETURN v_total;
  END total_amount;
END pkg_claims;
