SELECT  DATENAME(dw, CreationDate) AS dow, pt.name, COUNT(*) AS cnt

FROM {{schema}}.Posts p
INNER JOIN {{schema}}.posttypes pt ON p.posttypeid=pt.id

WHERE CreationDate >= '2020-01-01T00:00:00'

GROUP BY DATENAME(dw, CreationDate), name
ORDER BY name, cnt
