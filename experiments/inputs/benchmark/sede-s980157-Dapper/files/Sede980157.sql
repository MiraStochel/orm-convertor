select

round ( 100*UpVotes / ( UpVotes + DownVotes + 0.1 ), 0) AS UpRatio,
count(*) AS N

FROM

(SELECT * FROM {{schema}}.Users U Where U.UpVotes + U.DownVotes > 100) a

  
GROUP BY
 round ( 100*UpVotes / ( UpVotes + DownVotes + 0.1 ), 0)

 
ORDER BY
  UpRatio ASC
