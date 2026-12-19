SELECT  TOP 700
TagName, COUNT(ClosedPost.Id) / CONVERT(FLOAT,COUNT(*)) AS ClosedRatio, COUNT(*) AS QuestionCount
FROM {{schema}}.Tags
    INNER JOIN {{schema}}.PostTags ON PostTags.TagId = Tags.Id
    INNER JOIN {{schema}}.Posts ON PostTags.PostId = Posts.Id
    LEFT JOIN {{schema}}.Posts ClosedPost ON Posts.Id = ClosedPost.Id AND ClosedPost.ClosedDate != ''
WHERE Posts.PostTypeId = 1
GROUP BY TagName
ORDER BY COUNT(ClosedPost.Id) / CONVERT(FLOAT,COUNT(*)) DESC
