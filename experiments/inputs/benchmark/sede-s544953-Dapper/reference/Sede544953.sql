SELECT 
AVG(CAST(Score AS Float)) AS 'AverageScore'
FROM {{schema}}.Posts
WHERE PostTypeId = 2
AND OwnerUserId = @UserId;
