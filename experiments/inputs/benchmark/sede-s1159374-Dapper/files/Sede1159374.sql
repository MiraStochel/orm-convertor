SELECT  year(p.creationdate) as y
, month(p.creationdate) as m
, count_big(1) as num_answers
, avg(cast(u.reputation as bigint)) as avg_rep
, max(u.reputation) as max_rep
from {{schema}}.posts p
join {{schema}}.users u
  on p.owneruserid = u.id
where p.posttypeid = 2
  and p.creationdate >= '2019-01-01'
group by year(p.creationdate)
, month(p.creationdate)
order by 1,2,3;
