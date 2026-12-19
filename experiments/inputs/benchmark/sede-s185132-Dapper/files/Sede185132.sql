WITH  Base as 
(
  select p.Score
  from {{schema}}.Posts p
  where p.ClosedDate is not null
    and p.Score between -10 and 10
)
select
  b.Score,
  count(b.Score) [count]
from Base b
group by b.Score
order by b.Score asc
