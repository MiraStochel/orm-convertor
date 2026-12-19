SELECT  eomonth(p.CreationDate) [month],
  COUNT(p.Id) AS [Questions],
  SUM(p.AnswerCount) AS [Answers]
FROM {{schema}}.Posts p
WHERE p.CreationDate >= @Date1 AND p.CreationDate <= @Date2
  and (p.PostTypeId=1)
----  and (p.ClosedDate IS NULL) 
---- counting all questions
GROUP BY eomonth(p.CreationDate)
ORDER BY eomonth(p.CreationDate)
