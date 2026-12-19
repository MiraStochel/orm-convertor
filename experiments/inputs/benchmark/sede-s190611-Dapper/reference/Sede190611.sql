SELECT 
  pl.PostId as Post_Link,
  count(pl.PostId) as Number_of_Links
from {{schema}}.PostLinks pl
join {{schema}}.Posts p on p.ParentId = pl.PostId
where p.OwnerUserId = @UserId
group by pl.PostId
order by Number_of_Links desc
