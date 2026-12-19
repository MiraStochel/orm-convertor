SELECT 
  AVG(1.0 *
    CASE
      WHEN Votes.VoteTypeId = 1 THEN 15
      WHEN Votes.VoteTypeId = 3 THEN -2
      WHEN Posts.PostTypeId = 1 THEN 5
      ELSE 10
    END) AS Rep,
  Posts.PostTypeId
FROM {{schema}}.Posts, {{schema}}.Votes
WHERE
  Votes.PostId = Posts.Id
  AND
  Votes.VoteTypeId <= 3
  AND
  Posts.PostTypeId <= 2
GROUP BY Posts.PostTypeId
