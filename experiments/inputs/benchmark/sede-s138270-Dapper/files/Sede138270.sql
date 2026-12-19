SELECT
p2.ViewCount,
p.Score
FROM {{schema}}.Posts p JOIN {{schema}}.Posts p2 ON p.Id = p2.Id 
WHERE p.PostTypeId = 2 AND p.OwnerUserId = @userid
ORDER BY ViewCount DESC
