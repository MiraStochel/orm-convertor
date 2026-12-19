WITH  GitHubUsers AS (
  SELECT 
    u.Id, 
    COUNT(a.Id) as answersCount,
    SUM(a.Score) as answersScore
  FROM {{schema}}.Users u
  LEFT JOIN {{schema}}.Posts a ON a.PostTypeId = 2 AND a.OwnerUserId = u.Id
  WHERE u.WebsiteUrl LIKE '%github%'
  GROUP BY u.Id
)

SELECT  u.Id, 
        u.WebsiteUrl, 
        u.UpVotes, 
        u.Reputation, 
        u.AboutMe,
        g.answersCount,
        g.answersScore 
FROM GitHubUsers g
JOIN {{schema}}.Users u ON u.Id = g.Id
WHERE answersCount >= 1
