SELECT 
  DATEDIFF(day, p.CreationDate, v.CreationDate) AS Days,
  COUNT(v.Id) AS Count,
  COUNT(v.Id) * 100.0 / SUM(COUNT(v.Id)) OVER () AS Percentage
---see: https://stackoverflow.com/questions/46909494/percentage-from-total-sum-after-group-by-sql-server
FROM {{schema}}.Votes v INNER JOIN {{schema}}.Posts p ON v.PostId=p.Id
WHERE p.PostTypeId=1
----only questions
GROUP BY DATEDIFF(day, p.CreationDate, v.CreationDate)
ORDER BY DATEDIFF(day, p.CreationDate, v.CreationDate)
