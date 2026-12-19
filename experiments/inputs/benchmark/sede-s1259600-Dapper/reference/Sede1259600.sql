WITH postgroups_cte AS (
SELECT
  u.Id AS uid,
  SUM(p.Score) AS sco,
  CAST(COUNT(p.Id)/@mult AS int) AS pgroup
  FROM {{schema}}.Users u INNER JOIN {{schema}}.Posts p ON p.OwnerUserId=u.Id
  GROUP BY u.Id
)

SELECT
  pgroup,
  AVG(CAST(sco AS decimal)) AS Average
FROM postgroups_cte
GROUP BY pgroup
ORDER BY pgroup DESC
