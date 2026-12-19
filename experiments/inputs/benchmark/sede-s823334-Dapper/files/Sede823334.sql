SELECT 
  u.displayname,
  u.reputation as ActualRep,
  count(a.id) as NumAnswers,
  LastAccessDate 
  
from 
  {{schema}}.posts q,
  {{schema}}.posts a,
  {{schema}}.users u
  
where 
  q.tags like '%vba%'
  and a.owneruserid = u.id
  and a.parentid = q.id
  

group by
  u.displayname,
  u.reputation,
  LastAccessDate
  
order by
  u.reputation desc
