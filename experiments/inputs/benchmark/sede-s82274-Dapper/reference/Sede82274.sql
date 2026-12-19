SELECT 
    TagName,
    CAST(SUM(Posts.Score) AS FLOAT)/COUNT(*) AS Reputation
FROM {{schema}}.Tags
    INNER JOIN {{schema}}.PostTags ON PostTags.TagId = Tags.id
    INNER JOIN {{schema}}.Posts ON Posts.ParentId = PostTags.PostId
GROUP BY TagName
HAVING COUNT(*) > 5000
ORDER BY Reputation DESC
