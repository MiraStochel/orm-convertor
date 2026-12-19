SELECT 
    DATEPART(HOUR, p.CreationDate) AS Hour,
    --Count(*) AS Amount,
    --SUM(CASE WHEN VoteTypeId = 2 THEN 1 ELSE 0 END) AS UpVotes,
    --SUM(CASE WHEN VoteTypeId = 3 THEN 1 ELSE 0 END) AS DownVotes,
    (CAST(SUM(CASE WHEN VoteTypeId = 2 THEN 1 ELSE 0 END) AS float) / CAST(SUM(CASE WHEN VoteTypeId = 3 THEN 1 ELSE 0 END) AS float)) AS UpVoteDownVoteRatio
FROM
    {{schema}}.Votes v
    join {{schema}}.Posts p on p.Id = PostId 
where p.Score >= 0
GROUP BY
    DATEPART(HOUR, p.CreationDate)
ORDER BY
    DATEPART(HOUR, p.CreationDate)
