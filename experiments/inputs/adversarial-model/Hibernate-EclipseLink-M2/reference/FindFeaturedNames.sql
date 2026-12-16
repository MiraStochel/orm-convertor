SELECT v.Name FROM {{schema}}.Venues AS v WHERE v.City = N'Brno'
UNION ALL
SELECT x.Title FROM (SELECT e.Title FROM {{schema}}.Events AS e WHERE e.Capacity >= 500 ORDER BY e.Title DESC OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY) AS x
