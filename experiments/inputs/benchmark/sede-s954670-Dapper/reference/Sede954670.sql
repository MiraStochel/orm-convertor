SELECT
  p.OwnerUserId,
  p.OwnerDisplayName,
  p.Id
FROM
  {{schema}}.Posts p
WHERE
  p.OwnerUserId = @UserID AND
  p.PostTypeId = 1
