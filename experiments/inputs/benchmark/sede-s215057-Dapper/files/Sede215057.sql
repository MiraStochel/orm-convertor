SELECT  TOP 200 
  Id
FROM {{schema}}.Posts 
WHERE EXISTS (
  SELECT * FROM {{schema}}.Comments 
  WHERE Comments.Text LIKE 'While this link may answer the question, it is better to include the essential parts of the answer here%' 
  AND Comments.PostId = Posts.Id 
  AND Posts.LastEditDate > Comments.CreationDate
) ORDER BY Posts.CreationDate DESC
