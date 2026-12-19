SELECT  sum(upvote) as totup
, sum(downvote) as totdown
,  sum(upvote) *5 - sum(downvote)*2 as [score]
from (
   SELECT p.id
   , sum(case when v.votetypeid = 2 then 1 else 0 end) as upvote
   , sum(case when v.votetypeid = 3 then 1 else 0 end) as downvote
   from {{schema}}.posts p
   inner join {{schema}}.posttags pt on pt.postid = p.id
   inner join {{schema}}.tags t on t.id = pt.tagid
   inner join {{schema}}.votes v on v.postid = p.id
   where t.tagname= @tag
   and v.votetypeid in (2,3) -- upvote, downvote
   and p.posttypeid = 1 -- Q 
   group by p.id
) as basedata
