SELECT  TOP 30
  SUM(UpVotes) as upv,
  SUM(DownVotes) as downv
FROM {{schema}}.Users
ORDER BY upv DESC;
