SELECT  (CAST(cast(DATEPART(YYYY, b.Date) as varchar) + '-' + cast(DATEPART(MM, b.Date) as varchar) + '-01' as datetime)) as Month,
count(b.Id) as BadgesAwarded,
count(p.Id) as PostsMade
from {{schema}}.Badges b, {{schema}}.Users u, {{schema}}.Posts p
where b.UserId = u.Id
and p.OwnerUserId = u.Id
group by (CAST(cast(DATEPART(YYYY, b.Date) as varchar) + '-' + cast(DATEPART(MM, b.Date) as varchar) + '-01' as datetime))
