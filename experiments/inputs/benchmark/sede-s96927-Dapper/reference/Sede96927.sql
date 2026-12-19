SELECT  TOP 5000
Body as bodyWithJava
FROM {{schema}}.POSTS postsWithJava
INNER JOIN (
SELECT PostID as PostIDofJava
FROM {{schema}}.PostTags postTags
WHERE postTags.TagID=(
SELECT ID as TagIDofJava
FROM {{schema}}.Tags as TagData
WHERE TagName='java'
)) PostTagsJava
ON postsWithJava.Id=PostTagsJava.PostIDofJava
