SELECT 
  SUM(CASE
    WHEN Votes.VoteTypeId = 1 THEN 15
    WHEN Votes.VoteTypeId = 2 AND Posts.PostTypeId = 1 THEN 5
    WHEN Votes.VoteTypeId = 2 AND Posts.PostTypeId = 2 THEN 10
    WHEN Votes.VoteTypeId = 3 THEN -2
    WHEN Votes.VoteTypeId = 9 AND Votes.BountyAmount IS NOT NULL
    THEN Votes.BountyAmount
  END) AS EstimatedReputation
FROM {{schema}}.Votes, {{schema}}.Posts
WHERE
  Votes.VoteTypeId IN (1, 2, 3)
  AND
  Votes.PostId = Posts.Id
  AND
  Posts.OwnerUserId = @UserId
  AND
  Votes.CreationDate < @BeforeDate
  AND
  Posts.PostTypeId IN (1, 2)
