SELECT  q.Id,q.ViewCount,q.Title  from {{schema}}.Posts q
where (SELECT count(*) from {{schema}}.Posts a where a.ParentId = q.Id) = 0
and CommunityOwnedDate is null and ClosedDate is null and q.ParentId is null 
and AcceptedAnswerId is null order by ViewCount desc
