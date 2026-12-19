WITH  user_questions as (
  select OwnerUserId, 
         count(*) number_asked, 
         avg(Score*1.0) score
  from {{schema}}.Posts
  where PostTypeId = 1
        and OwnerUserId is not null
  group by OwnerUserId
)

select number_asked, 
       avg(score) avg_score
from user_questions
group by number_asked
