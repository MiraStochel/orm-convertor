SELECT  left(t.TagName,8) AS Tag, YEAR(p.CreationDate) AS y,
COUNT(p.Id) AS NumPosts
FROM {{schema}}.Tags t 
  JOIN {{schema}}.PostTags pt ON pt.TagID = t.Id
  JOIN {{schema}}.Posts p ON p.Id = pt.PostId
  WHERE (t.TagName LIKE '%python%')
  AND YEAR(p.CreationDate) >= 2013
GROUP BY left(t.TagName,8), YEAR(p.CreationDate)
ORDER BY y, Tag DESC
;
