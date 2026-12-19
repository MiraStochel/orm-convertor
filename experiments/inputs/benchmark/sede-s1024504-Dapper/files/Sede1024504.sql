WITH  PostNo AS (
  SELECT
    Id AS PostId,
    RANK() OVER (PARTITION BY ParentId ORDER BY Id) AS N
  FROM {{schema}}.Posts
  WHERE
    ParentId IS NOT NULL
),
VoteRep AS (
  SELECT 1 AS VoteTypeId, 15 AS Rep
  UNION
  SELECT 2, 10
  UNION
  SELECT 3, -2
),
Raw AS (
  SELECT
    PostNo.PostId,
    SUM(VoteRep.Rep) AS Rep,
    MIN(PostNo.N) AS N
  FROM PostNo, {{schema}}.Votes, VoteRep
  WHERE
    Votes.PostId = PostNo.PostId
    AND
    VoteRep.VoteTypeId = Votes.VoteTypeId
  GROUP BY PostNo.PostId
)
SELECT
  N,
  COUNT(*) AS Count,
  AVG(1.0 * Rep) AS Rep
FROM Raw
GROUP BY N
ORDER BY N
