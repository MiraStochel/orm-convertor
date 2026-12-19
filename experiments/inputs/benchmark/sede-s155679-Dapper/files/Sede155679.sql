SELECT  q.Id, 
       min(datediff(minute, q.CreationDate, a.CreationDate))
       as [TimeInterval] 
       from {{schema}}.Posts q
  inner join {{schema}}.Posts a on a.ParentId=q.Id and a.Id = q.AcceptedAnswerID
group by q.Id
order by q.Id asc
