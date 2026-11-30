WITH params AS (SELECT DATE '2026-06-30' AS as_of FROM dual)
SELECT p.id, p.policy_number
FROM policies p CROSS JOIN params
-- Select only ACTIVE policies where as_of is within
-- the coverage period, including both boundary dates.
WHERE p.status = 'ACTIVE'
  AND params.as_of >= p.active_from
  AND params.as_of <= p.active_to
ORDER BY p.id
