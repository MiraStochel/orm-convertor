SELECT  datetimefromparts(datepart(year, creationdate), datepart(month, creationdate), 1, 0, 0, 0, 0) date, count(*) count
from {{schema}}.posts
where posttypeid = 2
group by datepart(year, creationdate), datepart(month, creationdate)
order by datepart(year, creationdate), datepart(month, creationdate)
