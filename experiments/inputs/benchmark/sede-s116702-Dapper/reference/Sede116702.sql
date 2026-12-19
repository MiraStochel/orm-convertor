SELECT 
    cast(floor(cast(p.creationdate as float)/7.0)*7 as datetime) as postweek
    ,sum(case when v.votetypeid = 2 then 1 else 0 end) * 1.0
    / count(distinct postid) as upvotes_per_question
from {{schema}}.votes v
inner join {{schema}}.posts p
on
      p.id = v.postid
  and floor(cast(v.creationdate as float)/7.0)
    = floor(cast(p.creationdate as float)/7.0) -- vote during first week of post
where p.posttypeid = 1
group by cast(floor(cast(p.creationdate as float)/7.0)*7 as datetime)
order by postweek
