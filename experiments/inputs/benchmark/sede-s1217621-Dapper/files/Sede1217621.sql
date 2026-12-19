SELECT 
  CONVERT(nvarchar(7), Answer.CreationDate, 23) AS Month,
  COUNT(Answer.Id) AS Answers

FROM {{schema}}.Posts as Answer
JOIN {{schema}}.Posts as Question ON Question.Id = Answer.ParentId

WHERE Question.PostTypeId = 1 -- Question
  AND Answer.PostTypeId = 2 -- Answer
  --AND Question.ClosedDate IS NULL -- Exclude Closed questions
  AND (Question.Tags LIKE '%<amazon-%' OR Question.Tags LIKE '%<aws-%')
  AND Answer.OwnerUserId = @UserId

GROUP BY CONVERT(nvarchar(7), Answer.CreationDate, 23)
ORDER BY CONVERT(nvarchar(7), Answer.CreationDate, 23)
