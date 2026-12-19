SELECT  CAST(Posts.CreationDate AS DATE) as asked, count(1) as questions
from (
  SELECT Min(Id) as Id, OwnerUserId
  from {{schema}}.Posts
  group by OwnerUserId
) temp, {{schema}}.Posts
where temp.Id = Posts.Id
  and CAST(Posts.CreationDate AS DATE) between '01/01/2017' and '01/01/2018'
  and DATEPART(dw,CAST(Posts.CreationDate AS DATE)) in (2, 3, 4, 5, 6)
group by CAST(Posts.CreationDate AS DATE)
order by CAST(Posts.CreationDate AS DATE)
