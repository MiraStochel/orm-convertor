SELECT  [Month], 
       sum(ViewCount) QueViewCount
from
(
  SELECT CAST(
      cast(DATEPART(YYYY, CreationDate) as varchar) + '-' + cast(DATEPART(MM, CreationDate) as varchar) + '-01'
    as datetime) [Month], 
    ViewCount
     
  from {{schema}}.Posts p
) as X
group by [Month]
order by [Month] asc
