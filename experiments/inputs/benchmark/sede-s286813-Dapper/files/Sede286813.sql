SELECT  
    Id, DisplayName, Reputation, CreationDate
    -- COUNT(*) AS ReppedUsers
FROM {{schema}}.Users
WHERE 
    Reputation >= 15
ORDER BY CreationDate DESC
