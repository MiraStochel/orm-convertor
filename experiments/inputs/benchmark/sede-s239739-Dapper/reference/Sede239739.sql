WITH  user_sample as(
select count(*) N, 
       sum(case when PostTypeId = 1 then 1.0 end) questions,
       sum(case when PostTypeId = 2 then 1.0 end) answers
from {{schema}}.Posts
where PostTypeId in (1,2)
group by OwnerUserId
)

select N,
       sum(questions) questions,
       sum(answers) answers,
       sum(answers) + sum(questions) posts
from user_sample
group by N
