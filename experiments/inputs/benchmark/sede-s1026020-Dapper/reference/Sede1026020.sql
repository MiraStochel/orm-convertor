SELECT  TOP 20000 Id, Body, Title, Tags, AnswerCount, Score, ViewCount, CommentCount
FROM {{schema}}.Posts
WHERE CreationDate >= '2019-01-01'
      AND PostTypeId = 1
