SELECT  AVG(LEN(Body)) As Length FROM {{schema}}.Posts
WHERE PostTypeId = 2
AND OwnerUserId = @UserId
