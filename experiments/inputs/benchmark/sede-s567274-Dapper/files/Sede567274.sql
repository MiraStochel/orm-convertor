SELECT  OwnerUserId [UserId]
, sum(case when PostTypeId = 1 then 1 else 0 end) [QuestionsCount]
, sum(case when PostTypeId = 2 then 1 else 0 end) [AnswersCount]
, sum(case when PostTypeId = 1 then Score else 0 end) [QuestionsScore]
, sum(case when PostTypeId = 2 then Score else 0 end) [AnswersScore]
from {{schema}}.Posts p
where exists (
  SELECT *
  from {{schema}}.Users u
  where u.Id = p.OwnerUserId
  and (upper(u.Location) like '%LATVIJA%' 
    or upper(u.Location) like '%LATVIA%' 
    or upper(u.Location) = 'LV'
  )
)
group by OwnerUserId
