DECLARE
  n NUMBER;
BEGIN
  SELECT COUNT(*) INTO n FROM user_tables WHERE table_name = 'CLAIM_AUDIT';
  IF n = 0 THEN
    EXECUTE IMMEDIATE q'[
      CREATE TABLE claim_audit (
        id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        claim_id NUMBER(12) NOT NULL REFERENCES claims(id),
        old_status VARCHAR2(16) NOT NULL CHECK (old_status IN ('OPEN','IN_REVIEW','APPROVED','REJECTED')),
        new_status VARCHAR2(16) NOT NULL CHECK (new_status IN ('OPEN','IN_REVIEW','APPROVED','REJECTED')),
        changed_at TIMESTAMP DEFAULT SYSTIMESTAMP NOT NULL,
        reason VARCHAR2(200 CHAR),
        CONSTRAINT p07_audit_fault_ck CHECK (claim_id <> 970707)
      )
    ]';
  ELSE
    SELECT COUNT(*) INTO n
    FROM user_tab_columns
    WHERE table_name = 'CLAIM_AUDIT'
      AND column_name = 'REASON'
      AND data_type = 'VARCHAR2'
      AND char_used = 'B'
      AND data_length = 200;

    IF n = 1 THEN
      EXECUTE IMMEDIATE
        'ALTER TABLE claim_audit MODIFY (reason VARCHAR2(200 CHAR))';
    END IF;
  END IF;
END;
-- @statement
SELECT table_name FROM user_tables WHERE table_name = 'CLAIM_AUDIT'
-- @statement
SELECT constraint_name, status, validated
FROM user_constraints
WHERE table_name = 'CLAIM_AUDIT' AND constraint_name = 'P07_AUDIT_FAULT_CK'

-- @statement
SELECT column_name, data_type, data_length, char_length, char_used
FROM user_tab_columns
WHERE table_name = 'CLAIM_AUDIT'
AND column_name = 'REASON'
