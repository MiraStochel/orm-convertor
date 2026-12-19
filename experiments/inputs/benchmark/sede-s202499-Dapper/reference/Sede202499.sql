SELECT  TagName
FROM {{schema}}.Tags
WHERE Count = 1
  and ExcerptpostId is null
  and WikiPostId is null
ORDER BY Id
