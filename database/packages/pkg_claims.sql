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
  PROCEDURE transition_status(
    p_claim_id IN NUMBER,
    p_customer_ref IN VARCHAR2,
    p_expected_status IN VARCHAR2,
    p_new_status IN VARCHAR2,
    p_reason IN VARCHAR2,
    p_outcome OUT VARCHAR2);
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
   procedure summarize_claim_window (
      p_policy_id    in number,
      p_from_date    in date,
      p_to_date      in date,
      p_claim_count  out number,
      p_total_amount out number
   ) is
   begin
      select count(*),
             nvl(
                sum(amount),
                0
             )
        into
         p_claim_count,
         p_total_amount
        from claims
       where policy_id = p_policy_id
         and incident_date >= trunc(p_from_date)
         and incident_date < trunc(p_to_date) + 1;
   end summarize_claim_window;
  FUNCTION total_amount(p_policy_id IN NUMBER) RETURN NUMBER IS
    v_total NUMBER;
  BEGIN
    SELECT NVL(SUM(amount), 0) INTO v_total FROM claims WHERE policy_id = p_policy_id;
    RETURN v_total;
  END total_amount;

  PROCEDURE transition_status(
    p_claim_id IN NUMBER,
    p_customer_ref IN VARCHAR2,
    p_expected_status IN VARCHAR2,
    p_new_status IN VARCHAR2,
    p_reason IN VARCHAR2,
    p_outcome OUT VARCHAR2
  ) IS
    v_current_status claims.status%TYPE;
    v_customer_ref policies.customer_ref%TYPE;
  BEGIN
    BEGIN
      SELECT c.status, p.customer_ref
        INTO v_current_status, v_customer_ref
        FROM claims c
        JOIN policies p ON p.id = c.policy_id
       WHERE c.id = p_claim_id
       FOR UPDATE OF c.status, p.customer_ref;
    EXCEPTION
      WHEN NO_DATA_FOUND THEN
        p_outcome := 'NOT_FOUND_OR_NOT_OWNED';
        RETURN;
    END;

    IF v_customer_ref <> p_customer_ref THEN
      p_outcome := 'NOT_FOUND_OR_NOT_OWNED';
      RETURN;
    END IF;

    IF v_current_status <> p_expected_status THEN
      p_outcome := 'STATUS_CONFLICT';
      RETURN;
    END IF;

    UPDATE claims
       SET status = p_new_status
     WHERE id = p_claim_id
       AND status = p_expected_status;

    IF SQL%ROWCOUNT <> 1 THEN
      p_outcome := 'STATUS_CONFLICT';
      RETURN;
    END IF;

    INSERT INTO claim_audit (claim_id, old_status, new_status, reason)
    VALUES (p_claim_id, p_expected_status, p_new_status, p_reason);

    p_outcome := 'UPDATED';
  END transition_status;
END pkg_claims;
