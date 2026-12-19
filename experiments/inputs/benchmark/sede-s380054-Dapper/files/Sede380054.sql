SELECT  TOP 100 Rep, OwnerDisplayName, OwnerUserId, dt 
FROM (
    SELECT MAX(Score) Rep, OwnerDisplayName, OwnerUserId, convert(varchar, CreationDate, 101) dt
        FROM {{schema}}.Posts
        GROUP BY OwnerDisplayName, OwnerUserId, convert(varchar, CreationDate, 101)
    ) a
ORDER BY Rep DESC
