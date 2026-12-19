WITH  resolved_Qs as (
select Id as ResolvedQuestionId, AcceptedAnswerId, Score from {{schema}}.Posts 
where PostTypeId = 1 and AnswerCount > 0
and AcceptedAnswerId is not null
),

topScores as (
select max(Score) as TopScore, ParentId as QuestionId from {{schema}}.Posts
where PostTypeId = 2 and ParentId is not null
group by ParentId
),

topScorerAcceptedAs as (
select AcceptedAnswerId, ResolvedQuestionId, Score from resolved_Qs
inner join topScores on resolved_Qs.ResolvedQuestionId = topScores.QuestionId
where resolved_Qs.Score = topScores.TopScore
)


select
(select count(*)  from resolved_Qs) - (select count(*)  from topScorerAcceptedAs) as difference

union
select count(*)  from resolved_Qs

union
select count(*)  from topScores
