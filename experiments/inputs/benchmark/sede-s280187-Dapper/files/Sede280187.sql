SELECT  Id, DisplayName, (
 (SELECT MAX(Score) FROM
   (SELECT TOP 50 PERCENT Score FROM {{schema}}.Posts WHERE OwnerUserId = Users.Id ORDER BY Score) AS BottomHalf)
 +
 (SELECT MIN(Score) FROM
   (SELECT TOP 50 PERCENT Score FROM {{schema}}.Posts WHERE OwnerUserId = Users.Id ORDER BY Score DESC) AS TopHalf)
) / 2 AS MedianScore
FROM {{schema}}.Users
WHERE (
  SELECT COUNT(*)
  FROM {{schema}}.Posts
  WHERE OwnerUserId = Users.Id
) > 10
ORDER BY MedianScore desc
