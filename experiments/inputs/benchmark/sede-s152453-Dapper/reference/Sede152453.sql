SELECT  year(creationdate) as year, 
sum(cast(viewcount as bigint)) / count(id) as average_views
from {{schema}}.posts
group by year(creationdate)
