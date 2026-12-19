WITH  Raw AS (
  SELECT
    Posts.OwnerUserId AS UserId,
    Votes.CreationDate AS VoteDay,
    Votes.Id AS VoteId,
    Votes.PostId,
    Votes.VoteTypeId,
    Votes.BountyAmount
  FROM {{schema}}.Posts, {{schema}}.Votes
  WHERE
    Votes.PostId = Posts.Id
    AND
    Posts.OwnerUserId > 0
),
Raw2 AS (
  SELECT UserId, MIN(VoteDay) AS FirstVoteDay
  FROM Raw
  GROUP BY UserId
),
Raw3 AS (
  SELECT
    Raw.UserId,
    Raw.VoteDay,
    Raw.PostId,
    Raw.VoteId,
    Raw.BountyAmount,
    SUM(BountyAmount) OVER (PARTITION BY Raw.UserId) AS StartBounty
  FROM Raw, Raw2
  WHERE
    Raw.UserId = Raw2.UserId
    AND
    DATEDIFF(day, Raw2.FirstVoteDay, Raw.VoteDay) < @FirstDays
    AND
    Raw.VoteTypeId = 9
)
SELECT TOP 100 *
FROM Raw3
ORDER BY StartBounty DESC, UserId, VoteId
