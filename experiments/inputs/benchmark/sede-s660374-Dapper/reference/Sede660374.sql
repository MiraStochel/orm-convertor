SELECT  

cast(sum(hasAccepted) as float) / count(acc.id) as ratio,
count(acc.id) as numQuestions,
sum(hasAccepted) as numAccepts

from

(
SELECT
  fq.id as id,
  case when sum(case when a.score > 0 then 1 else 0 end) > 0 then 1 else 0 end as hasPositiveAnswer,
  case when count(fq.accepted) > 0 then 1 else 0 end as hasAccepted
from
(
  SELECT 
    q.id as id,
    q.AcceptedAnswerId as accepted
  from {{schema}}.posts q
  join {{schema}}.users u
  on q.owneruserid = u.id
  where
    q.posttypeid = 1 and
    q.score > @minQScore and
    u.reputation > q.score * 5 + 1

) as fq
join {{schema}}.posts a
on fq.id = a.parentid
group by fq.id
) as acc
where hasPositiveAnswer > 0
