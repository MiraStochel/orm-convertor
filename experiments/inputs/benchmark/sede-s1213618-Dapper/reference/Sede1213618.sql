SELECT 
  CONVERT(nvarchar(4), Question.CreationDate, 23) AS Year,
  COUNT(Answer.Id) AS Answers

FROM {{schema}}.Posts as Question
JOIN {{schema}}.Posts as Answer ON Question.Id = Answer.ParentId

WHERE Question.PostTypeId = 1 -- Question
  AND Answer.PostTypeId = 2 -- Answer
  AND Question.ClosedDate IS NULL -- Exclude Closed questions
  AND (Question.Tags LIKE '%<amazon-%' OR Question.Tags LIKE '%<aws-%')
  AND Answer.OwnerUserId = @UserId

GROUP BY CONVERT(nvarchar(4), Question.CreationDate, 23)
ORDER BY CONVERT(nvarchar(4), Question.CreationDate, 23)
