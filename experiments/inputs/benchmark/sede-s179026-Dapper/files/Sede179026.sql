SELECT  DisplayName, Reputation, UpVotes, DownVotes, UpVotes+DownVotes as TotalVotes, 
ROUND(UpVotes*1.0/(DownVotes+UpVotes)*100.0,1) as UpvotePercentage
FROM {{schema}}.Users
WHERE UpVotes+DownVotes >0
ORDER BY ROUND(UpVotes*1.0/(DownVotes+UpVotes)*100.0,1) asc
