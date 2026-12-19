SELECT  DisplayName, DownVotes, UpVotes, (DownVotes - UpVotes) as Difference
FROM {{schema}}.Users
WHERE DownVotes > Upvotes 
ORDER BY Difference DESC
