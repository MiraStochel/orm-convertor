SELECT  Id, Tags
FROM {{schema}}.POSTS
Where PostTypeId = 1 AND
  Tags IS NOT NULL
ORDER BY CreationDate DESC
