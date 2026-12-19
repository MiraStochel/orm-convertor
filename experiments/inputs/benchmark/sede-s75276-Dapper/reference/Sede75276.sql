SELECT  *, COUNT(*) AS Count FROM
(
  SELECT CAST(
      CAST(DATEPART(YYYY, CreationDate) AS varchar) + '-' + CAST(DATEPART(MM, CreationDate) AS varchar) + '-01'
    AS DATETIME) [Month], 
    t.TagName,
    (SELECT count(*) FROM {{schema}}.Posts pp where pp.ParentId = p.id) AS [Answers]
  FROM {{schema}}.Posts p 
  JOIN {{schema}}.PostTags pt ON pt.PostId = p.Id
  JOIN {{schema}}.Tags t ON t.Id = pt.TagId
  AND TagId IN 
  (
    SELECT TOP 500 Id FROM {{schema}}.Tags 
    ORDER BY Count DESC
  )
) AS X
WHERE [Month] >= CAST('2012-01-01' as datetime)
AND [Month] < CAST('2013-01-01' as datetime)
AND [Answers] = 0
GROUP BY TagName, Answers, [Month]
ORDER BY [Month] ASC, TagName ASC
