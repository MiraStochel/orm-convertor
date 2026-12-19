SELECT  TOP 50 TagName,
  COUNT (*) AS freq
FROM {{schema}}.Tags
  INNER JOIN {{schema}}.PostTags ON PostTags.TagId = Tags.id
  INNER JOIN {{schema}}.Posts ON Posts.id = PostTags.PostId
WHERE Posts.Score < -10
GROUP BY TagName
ORDER BY freq DESC
