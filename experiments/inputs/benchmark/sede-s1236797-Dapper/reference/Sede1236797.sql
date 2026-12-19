SELECT 
DATEDIFF(day, p.CreationDate, v.CreationDate) AS Days,
  COUNT(v.Id) AS Count
FROM {{schema}}.Votes v INNER JOIN {{schema}}.Posts p ON v.PostId=p.Id
WHERE p.PostTypeId=1
---only questions
GROUP BY DATEDIFF(day, p.CreationDate, v.CreationDate) 
ORDER BY DATEDIFF(day, p.CreationDate, v.CreationDate)
