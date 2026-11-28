MERGE INTO policies p USING (
 SELECT 101 id, 'POL-101' policy_number, 'CUSTOMER-A' customer_ref, DATE '2026-01-01' active_from, DATE '2026-12-31' active_to, 'ACTIVE' status FROM dual
 UNION ALL SELECT 102, 'POL-102', 'CUSTOMER-B', DATE '2026-01-01', DATE '2026-06-30', 'ACTIVE' FROM dual
 UNION ALL SELECT 103, 'POL-103', 'CUSTOMER-A', DATE '2026-01-01', DATE '2026-12-31', 'SUSPENDED' FROM dual
 UNION ALL SELECT 104, 'POL-104', 'CUSTOMER-B', DATE '2026-01-01', DATE '2026-12-31', 'ACTIVE' FROM dual
) s ON (p.id=s.id)
WHEN MATCHED THEN UPDATE SET p.policy_number=s.policy_number,p.customer_ref=s.customer_ref,p.active_from=s.active_from,p.active_to=s.active_to,p.status=s.status
WHEN NOT MATCHED THEN INSERT (id,policy_number,customer_ref,active_from,active_to,status) VALUES (s.id,s.policy_number,s.customer_ref,s.active_from,s.active_to,s.status)
-- @statement
MERGE INTO claims c USING (
 SELECT 1001 id, 101 policy_id, DATE '2026-03-01' incident_date, DATE '2026-03-02' reported_at, 500 amount, 'OPEN' status, 'Synthetic claim A' description FROM dual
 UNION ALL SELECT 1002,101,DATE '2026-04-01',DATE '2026-04-02',1000,'IN_REVIEW','Synthetic claim B' FROM dual
 UNION ALL SELECT 1003,102,DATE '2026-06-30',DATE '2026-07-01',250,'APPROVED','Synthetic claim C' FROM dual
) s ON (c.id=s.id)
WHEN MATCHED THEN UPDATE SET c.policy_id=s.policy_id,c.incident_date=s.incident_date,c.reported_at=s.reported_at,c.amount=s.amount,c.status=s.status,c.description=s.description
WHEN NOT MATCHED THEN INSERT (id,policy_id,incident_date,reported_at,amount,status,description) VALUES (s.id,s.policy_id,s.incident_date,s.reported_at,s.amount,s.status,s.description)
-- @statement
COMMIT
