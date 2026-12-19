SELECT 
    PostId, 
    up = sum(case when VoteTypeId = 2 then 1 else 0 end), 
    down = sum(case when VoteTypeId = 3 then 1 else 0 end)
from {{schema}}.Votes
where VoteTypeId in (2,3)
group by PostId
