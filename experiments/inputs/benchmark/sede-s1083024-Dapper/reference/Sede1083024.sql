SELECT 
  Posts.Id, Tags.TagName
FROM {{schema}}.Posts, {{schema}}.PostTags, {{schema}}.Tags
WHERE Posts.Id IN (
	SELECT Posts.Id
	FROM {{schema}}.Posts, {{schema}}.PostTags, {{schema}}.Tags
	WHERE Posts.Id=PostTags.PostId AND PostTags.TagId=Tags.Id AND (Tags.TagName LIKE '%devops%' OR Tags.TagName LIKE '%cloud%')
) AND Posts.Id=PostTags.PostId AND PostTags.TagId=Tags.Id
ORDER BY
	Posts.Id, Tags.TagName
