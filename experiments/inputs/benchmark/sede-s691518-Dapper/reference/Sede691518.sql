WITH  T as (
select 
  CASE
    WHEN u.location LIKE '%,%' THEN LOWER(RTRIM(LTRIM(RIGHT(u.location, Charindex(',', Reverse(u.location))-1))))
    ELSE LOWER(RTRIM(LTRIM(u.location)))
    END as loc, 
    count(p.Id) as total,
    sum(score) as score
from {{schema}}.Posts as p 
  JOIN {{schema}}.Users as u on p.OwnerUserId = u.id
where p.ParentId > 0
group by u.location
), S as (
select 
  loc,
  sum(total) as TotalQuestions,
  sum(score) as TotalScore
  
 from T 
 group by loc )
 
select 
    *
from S
