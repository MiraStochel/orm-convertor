SELECT  TOP 250
  u.DisplayName,
  u.Reputation, 
  Count(*) AS [AnswerCount],
  (SUM(p.Score) * 10 + COUNT(p.Id) * 15) / COUNT(p.Id) 
    AS 'AvgRepPerAnswer',
  Min(Len(p.Body)) AS [MinCharPerAns],
  Avg(Len(p.Body)) AS [AvgCharPerAns],
  Max(Len(p.Body)) AS [MaxCharPerAns]
   
FROM {{schema}}.Users u INNER JOIN {{schema}}.Posts p ON (u.Id = P.OwnerUserId)
WHERE 
  p.PostTypeId = 2
GROUP BY 
  u.DisplayName, u.Reputation
ORDER BY 
  Avg(Len(p.Body)) DESC
