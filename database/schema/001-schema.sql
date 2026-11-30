CREATE TABLE policies (
  id NUMBER(12) PRIMARY KEY,
  policy_number VARCHAR2(30) NOT NULL UNIQUE,
  customer_ref VARCHAR2(30) NOT NULL,
  active_from DATE NOT NULL,
  active_to DATE NOT NULL,
  status VARCHAR2(16) NOT NULL CHECK (status IN ('ACTIVE','SUSPENDED')),
  CONSTRAINT policy_dates CHECK (active_to >= active_from)
)
-- @statement
CREATE TABLE claims (
  id NUMBER(12) PRIMARY KEY,
  policy_id NUMBER(12) NOT NULL REFERENCES policies(id),
  incident_date DATE NOT NULL,
  reported_at DATE NOT NULL,
  amount NUMBER(12,2) NOT NULL CHECK (amount > 0),
  status VARCHAR2(16) NOT NULL CHECK (status IN ('OPEN','IN_REVIEW','APPROVED','REJECTED')),
  description VARCHAR2(200) NOT NULL
)
-- @statement
CREATE SEQUENCE claims_seq START WITH 2000 INCREMENT BY 1 MAXVALUE 999999999999 NOCYCLE CACHE 20
