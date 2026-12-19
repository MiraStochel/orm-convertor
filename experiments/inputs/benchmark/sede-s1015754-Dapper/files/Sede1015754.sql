SELECT  DATEADD(MONTH, DATEDIFF(MONTH, 0, CreationDate), 0) as YEAR, Percentage_Solved_Questions = SUM(CASE WHEN AcceptedAnswerId IS NOT NULL THEN 1 ELSE 0 END) / cast(COUNT(id) as float)
FROM {{schema}}.Posts
group by DATEADD(MONTH, DATEDIFF(MONTH, 0, CreationDate), 0)
order BY year
