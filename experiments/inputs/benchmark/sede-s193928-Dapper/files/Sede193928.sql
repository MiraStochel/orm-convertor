SELECT  TOP 50
   [Reputation]
  ,[DisplayName]
  ,[UpVotes]
  ,[DownVotes]
FROM {{schema}}.[Users]
ORDER BY [Reputation] DESC
