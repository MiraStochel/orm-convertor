SELECT 
  a.Id,
  q.Title,
  a.Score,
  FORMAT(a.CreationDate, 'yyyy-MM-dd') AS [Date]
FROM {{schema}}.Users u
  INNER JOIN {{schema}}.Posts a ON u.Id = a.OwnerUserId
  INNER JOIN {{schema}}.Posts q ON a.ParentID = q.Id
WHERE u.Id = @UserId
ORDER BY a.Score DESC, [Date] DESC
