SELECT  YEAR(a.CreationDate) AS [Year],
       MONTH(a.CreationDate) AS [Month],
       COUNT(a.Id) AS [Count]
FROM {{schema}}.Posts q
INNER JOIN {{schema}}.Posts a ON q.Id = a.ParentId
WHERE q.PostTypeId = 1
  AND q.ClosedDate IS NULL
  AND a.PostTypeId = 2
  AND a.Score >= 1
  AND a.OwnerUserId = @userid
  AND (q.OwnerUserId IS NULL
       OR q.OwnerUserId <> a.OwnerUserId)
  AND EXISTS
    (SELECT 1
     FROM {{schema}}.PostHistory ph
     WHERE ph.PostHistoryTypeId IN (4,5)
       AND ph.PostId = a.ParentId
       AND ph.UserId = a.OwnerUserId
       AND ABS(DATEDIFF(hh, ph.CreationDate, a.CreationDate)) < 12)
GROUP BY YEAR(a.CreationDate), MONTH(a.CreationDate)
ORDER BY YEAR(a.CreationDate) DESC, MONTH(a.CreationDate) DESC
