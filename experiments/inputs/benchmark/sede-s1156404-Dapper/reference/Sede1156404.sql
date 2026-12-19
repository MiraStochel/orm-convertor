WITH  a as
(
   select [Month], PostTypeId, Score,
           SUM(case when VoteTypeId = 2 then 1.00 when VoteTypeId = 3 then -1.00 else 0.00 end) quickVotes
   from {{schema}}.Votes v 
   join
   (   Select CAST(cast(DATEPART(YYYY, CreationDate) as float) + cast(DATEPART(MM, CreationDate) as float)/12 as float) [Month], 
          Score, Id, CreationDate, AnswerCount, PostTypeId from {{schema}}.Posts
   ) p 
       on p.Id = v.PostId 
       where DATEDIFF(day, p.CreationDate, v.CreationDate)
             BETWEEN 0 AND 30
       and p.PostTypeId in (1)
   group by [postId], [Month], PostTypeId, Score
) 

select [Month],
       sum(quickVotes) SumAfterMonth, 
       avg(quickVotes) ScoreAfterMonth,
       avg(Score*1.00) ScoreTotal
from a
group by [Month], PostTypeId
order by PostTypeId,[Month]
