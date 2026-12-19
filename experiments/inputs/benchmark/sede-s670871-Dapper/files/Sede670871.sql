SELECT  datepart(weekday, CreationDate) D,
       count(*) Posts
from {{schema}}.Posts
group by datename(weekday, CreationDate), datepart(weekday, CreationDate) 
order by D
