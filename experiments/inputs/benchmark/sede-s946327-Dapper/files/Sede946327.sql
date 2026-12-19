SELECT  *
FROM {{schema}}.PostHistory ph
WHERE ph.PostId = (SELECT t.WikiPostId FROM {{schema}}.Tags t WHERE t.TagName = @TagName)
ORDER BY CreationDate ASC
