SELECT  Count(q.Id) as count
FROM {{schema}}.Posts a
JOIN {{schema}}.Posts q on a.ParentId = q.Id
WHERE a.OwnerUserId = @UserId
and a.PostTypeId = 2
and q.AcceptedAnswerId is null
