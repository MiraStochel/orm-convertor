SELECT 
  datefromparts(Year(p.CreationDate),Month(p.CreationDate),1) as ym,
  count(distinct p.OwnerUserId) as users,
  sum(1) as total,
  sum(case when isnull(p.AcceptedAnswerId,0) = 0 then 1 else 0 end) as unanswered,
  sum(case when isnull(p.AcceptedAnswerId,0) = 0 then 0 else 1 end) as answered
from {{schema}}.Posts p
group by datefromparts(Year(p.CreationDate),Month(p.CreationDate),1)
order by datefromparts(Year(p.CreationDate),Month(p.CreationDate),1)
