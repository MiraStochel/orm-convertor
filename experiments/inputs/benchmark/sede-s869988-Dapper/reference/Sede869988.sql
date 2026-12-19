SELECT  [Month], 
  sum(case when 0 < 1 then 1 else 0 end) All_Questions,
  sum(case when AnswerCount > 0 then 1 else 0 end) Questions_with_Answers
FROM (
  SELECT cast(cast(DATEPART(YYYY, CreationDate) AS varchar) + '-' + cast(datepart(MM, CreationDate) AS varchar) + '-01' AS datetime) [Month],
    AnswerCount
  FROM {{schema}}.Posts p
  WHERE (ClosedDate IS NULL) AND
    (PostTypeId = 1) AND
    (Tags LIKE ('%' + @tagname + '%'))
) AS X
GROUP BY [Month]
ORDER BY [Month] ASC
