WITH  VoteRep AS (
  SELECT 1 AS VoteTypeId, 15 AS Rep
  UNION
  SELECT 2, 10
  UNION
  SELECT 3, -2
),
Raw AS (
  SELECT
    Users.Id,
    1.0 * SUM(VoteRep.Rep) / MIN(Users.Reputation) AS EstRep,
    MIN(Users.Reputation) AS Reputation
  FROM {{schema}}.Users, {{schema}}.Posts, {{schema}}.Votes, VoteRep
  WHERE
    Posts.OwnerUserId = Users.Id
    AND
    Votes.PostId = Posts.Id
    AND
    Votes.VoteTypeId = VoteRep.VoteTypeId
  GROUP BY Users.Id
),
Raw2 AS (
  SELECT Id, 1.0 * EstRep/Reputation AS RatioRaw
  FROM Raw
)
SELECT
  FLOOR(RatioRaw/0.01)*0.01 AS Ratio,
  COUNT(*) AS Count
FROM Raw2
GROUP BY RatioRaw/0.01
ORDER BY Ratio
