SELECT 
  Tags.TagName,
  AVG(CAST(ViewCount AS BIGINT)) AS AverageViewCount,
  COUNT(Posts.Id) AS QuestionCount 
FROM {{schema}}.Tags
JOIN {{schema}}.PostTags ON Tags.Id = PostTags.TagId
JOIN {{schema}}.Posts ON PostTags.PostId = Posts.Id
WHERE AcceptedAnswerId IS NOT NULL AND Tags.TagName = @TagName
GROUP BY Tags.TagName
ORDER BY AverageViewCount DESC
