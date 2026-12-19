SELECT  P.*
FROM (
  SELECT TOP(10000) Id
  FROM {{schema}}.Users
  ORDER BY Reputation DESC
) AS U
CROSS APPLY(
  SELECT TOP(5) *
  FROM {{schema}}.Posts P
  WHERE P.OwnerUserId = U.Id
  ORDER BY P.Score DESC
) AS P
