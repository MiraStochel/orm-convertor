SELECT  TOP 100 t.tagname Tagname, AVG(t.Count) Count, SUM(p.ViewCount) Views
FROM {{schema}}.TAGS t
  JOIN {{schema}}.POSTTAGS pt on pt.TagId=t.Id
  JOIN {{schema}}.Posts p on p.id=pt.PostId
GROUP BY t.tagname
ORDER BY SUM(p.ViewCount) DESC
