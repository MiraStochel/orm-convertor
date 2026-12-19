SELECT  p.Title, p.CreationDate, p.LastActivityDate, p.Tags,
'http://stackoverflow.com/questions/' + cast(p.Id as varchar(50)) as Link
from {{schema}}.Posts p
left join {{schema}}.PostLinks l on l.PostId = p.Id
left join {{schema}}.Votes v on p.Id = v.PostId
where
  p.PostTypeId = 1 -- Question
  and p.AnswerCount = 0
  and p.Score <= 0
  and l.Id is null
  and v.Id is null
  and p.ClosedDate is null
  and p.LastActivityDate <= @NoActivitySince
