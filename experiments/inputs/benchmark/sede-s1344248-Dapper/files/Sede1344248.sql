SELECT 
  TAG.id,
  TAG.TagName,
  count(*) AS numPosts
FROM {{schema}}.Posts
INNER JOIN {{schema}}.PostTags AS PT ON PT.PostId = Posts.Id
INNER JOIN {{schema}}.Tags AS TAG ON TAG.id = PT.TagId
WHERE PostTypeId = 1
GROUP BY TAG.id, TAG.TagName
ORDER BY numPosts DESC
