SELECT 
t.TagName,
COUNT(a.Id) AS NumAnswers,
SUM(a.Score) AS TotalScore,
AVG(a.Score + 0.0) AS AvgScore
FROM {{schema}}.Posts a
JOIN {{schema}}.Posts q ON a.ParentId = q.Id
JOIN {{schema}}.PostTags pt ON pt.PostId = q.Id
JOIN {{schema}}.Tags t ON t.Id = pt.TagId
WHERE a.PostTypeId = 2
GROUP BY t.tagName, t.Id
HAVING COUNT(a.Id) >= 1000
ORDER BY AvgScore DESC
