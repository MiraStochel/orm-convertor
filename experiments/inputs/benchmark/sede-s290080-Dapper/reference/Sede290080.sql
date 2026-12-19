SELECT  CONCAT(year(P.CreationDate), '-', month(P.CreationDate)) as YearMonth, COUNT(*) as PostCount
FROM {{schema}}.POSTS P
GROUP BY year(P.CreationDate), month(P.CreationDate)
ORDER BY year(P.CreationDate) DESC, month(P.CreationDate) DESC
