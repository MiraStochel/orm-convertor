SELECT  CONCAT(year(P.CreationDate), '-', month(P.CreationDate)) as YearMonth, 'Google' as TagName, COUNT(*) as PostCount
FROM {{schema}}.POSTS P
INNER JOIN {{schema}}.PostTags PT on (P.ID=PT.PostID)
INNER JOIN {{schema}}.Tags T on (PT.TagID=T.ID)
WHERE T.TagName LIKE 'google-app-engine'
   OR T.TagName LIKE 'google-bigquery'
   OR T.TagName LIKE 'google-cloud%'
   OR T.TagName LIKE 'google-compute-engine'
GROUP BY year(P.CreationDate), month(P.CreationDate)
ORDER BY year(P.CreationDate) DESC, month(P.CreationDate) DESC
