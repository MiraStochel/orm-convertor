SELECT  hours_to_first_answer, count(*) as answer_count from
(
SELECT qId, min(hours_to_answer) as hours_to_first_answer from 
(SELECT questions.Id as qId, questions.CreationDate as qCreationDate, answers.Id as aId, answers.CreationDate as aCreationDate, DATEDIFF(hour, questions.CreationDate, answers.CreationDate) as hours_to_answer
from 
(
SELECT * from {{schema}}.Posts where PostTypeId=1 and Id in (SELECT PostId from {{schema}}.PostTags)
) questions
inner join 
(
SELECT * from {{schema}}.Posts where PostTypeId=2 and ParentId in (SELECT PostId from {{schema}}.PostTags)
) answers on questions.Id = answers.ParentId) qa group by qId
) latency 
group by hours_to_first_answer
order by hours_to_first_answer
