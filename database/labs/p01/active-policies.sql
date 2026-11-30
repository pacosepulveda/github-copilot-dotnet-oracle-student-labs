WITH params AS (SELECT DATE '2026-06-30' AS as_of FROM dual)
SELECT p.id, p.policy_number
FROM policies p CROSS JOIN params
WHERE 1 = 0
ORDER BY p.id
