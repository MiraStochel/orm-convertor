SELECT 
  q.Title,
  q.CreationDate,
  q.Score,
  q.ViewCount
FROM {{schema}}.Posts q
LEFT JOIN {{schema}}.Posts a ON a.Id = q.AcceptedAnswerId
WHERE
      q.OwnerUserId =  @UserId
  AND a.OwnerUserId != @UserId
ORDER BY q.CreationDate DESC
