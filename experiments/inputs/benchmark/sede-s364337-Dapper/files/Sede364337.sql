SELECT 
  datepart(year,p.CreationDate) + (datepart(month,p.CreationDate)-1)/12.0 
    as ddd,
  count(*) as N
FROM {{schema}}.Posts p
WHERE 
  datepart(year, p.CreationDate) >= @startYear
  AND datepart(year, p.CreationDate) <= @endYear
GROUP BY 
  datepart(year,p.CreationDate) + (datepart(month,p.CreationDate)-1)/12.0
ORDER BY 
  datepart(year,p.CreationDate) + (datepart(month,p.CreationDate)-1)/12.0
