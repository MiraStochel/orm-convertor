SELECT  SUM( iif(q.acceptedanswerid = a.id,15,0) + iif(a.Score > 0, a.Score*10, 0)) [Reputation]
from
  {{schema}}.Posts a
  inner join {{schema}}.posts q on a.parentid = q.id
where
  q.closeddate is not null
  and not exists (SELECT 1 from {{schema}}.PostHistory where PostId=q.Id and CreationDate=q.ClosedDate and PostHistoryTypeId=10 and Comment in (101,1))
