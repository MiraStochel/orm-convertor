SELECT  
    AVG(CAST(Score AS float)) AS AverageAnswerScore
FROM
    {{schema}}.Posts
  WHERE
    PostTypeId = 1
