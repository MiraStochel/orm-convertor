SELECT  
  SUM(CASE WHEN a.VoteTypeId = 2 THEN 1 ELSE 0 END) AS UpVotes,
  SUM(CASE WHEN a.VoteTypeId = 3 THEN 1 ELSE 0 END) AS DownVotes,
  (CAST(SUM(CASE WHEN a.VoteTypeId = 2 THEN 1 ELSE 0 END) AS FLOAT) / COUNT(*)) * 100 AS UpVotePercentage,
  (CAST(SUM(CASE WHEN a.VoteTypeId = 3 THEN 1 ELSE 0 END) AS FLOAT) / COUNT(*)) * 100 AS DownVotePercentage
FROM {{schema}}.Votes a
  INNER JOIN {{schema}}.Posts b
    ON 
      a.PostId = b.Id
      AND b.PostTypeId IN (1,2) -- Only questions and answers
WHERE 
  b.OwnerUserId = @UserId
  AND a.VoteTypeId IN (2,3) -- Only up and down votes
