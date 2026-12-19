SELECT  q.title as Question, a.body as Answer
FROM {{schema}}.posts q INNER JOIN {{schema}}.posts a ON q.id = a.parentid
WHERE q.tags LIKE ('%<' + @TagName + '>%') 
ORDER BY a.score DESC
