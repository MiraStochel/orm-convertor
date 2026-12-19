SELECT  sum(case when votetypeid = 2 then 1 else 0 end) as upvotes
    , sum(case when votetypeid = 3 then 1 else 0 end) as downvotes
    , count(*) as total
from {{schema}}.votes
where postid = @id
and votetypeid in (2,3)
