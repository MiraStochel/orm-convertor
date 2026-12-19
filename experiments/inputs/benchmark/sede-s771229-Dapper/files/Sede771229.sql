SELECT  DATEADD(MONTH, DATEDIFF(MONTH, 0, CreationDate), 0) AS Month,
       COUNT(*) as Bounties
FROM   {{schema}}.Votes
WHERE  VoteTypeId = 8
  AND  CreationDate >= '2013-01-01'
GROUP BY DATEADD(MONTH, DATEDIFF(MONTH, 0, CreationDate), 0)
ORDER BY DATEADD(MONTH, DATEDIFF(MONTH, 0, CreationDate), 0)
