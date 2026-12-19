SELECT TOP 200
  count(*) AS NumAnswers,
  sum(case when q.AcceptedAnswerId = a.Id then 1 else 0 end) AS NumAccepted,
  CAST(sum(case when q.AcceptedAnswerId = a.Id then 1 else 0 end)*1.0/count(*) AS DECIMAL(3,2)) AS fraction,
  u.Id AS UserId,
  u.DisplayName AS Name
FROM {{schema}}.Posts a
INNER JOIN {{schema}}.Users u ON u.Id = a.OwnerUserId
INNER JOIN {{schema}}.Posts q ON a.ParentId = q.Id
WHERE 
  (q.OwnerUserId <> u.Id OR q.OwnerUserId IS NULL)   --no self answers
GROUP BY u.Id, u.DisplayName
ORDER BY NumAccepted DESC, NumAnswers DESC
