SELECT 
  'Users Table' AS Source,
  SUM(UpVotes) AS Ups,
  SUM(DownVotes) AS Downs
FROM {{schema}}.Users

UNION

SELECT
  'Votes Table' AS Source,
  COUNT(CASE WHEN VoteTypeId=2 THEN 1 ELSE NULL END) Ups,
  COUNT(CASE WHEN VoteTypeId=3 THEN 1 ELSE NULL END) Downs
FROM {{schema}}.Votes
