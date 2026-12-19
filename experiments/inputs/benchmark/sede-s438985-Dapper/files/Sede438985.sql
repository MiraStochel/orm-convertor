SELECT  vt.Name AS votetype,pt.Name AS posttype,COUNT(*) AS num
FROM {{schema}}.Votes v INNER JOIN {{schema}}.VoteTypes vt ON v.VoteTypeId=vt.Id INNER JOIN {{schema}}.Posts p ON
p.Id=v.PostId INNER JOIN {{schema}}.PostTypes pt ON p.PostTypeId=pt.Id
GROUP BY vt.Name,pt.Name
