SELECT  AVG(LEN(A.Body)) as AverageLength,
       AVG(A.Score) AS AnswerScore,
       AVG(A.Score) + STDEV(A.Score) AS PlusOneSigma,
       AVG(A.Score) - STDEV(A.Score) AS MinusOneSigma
FROM {{schema}}.Posts A INNER JOIN {{schema}}.Posts Q ON A.ParentID = Q.Id
WHERE A.PostTypeId = 2 AND
      LEN(A.Body) <= 20000 AND
      A.Id = Q.AcceptedAnswerID
GROUP BY ROUND(LEN(A.Body), -3) ORDER BY ROUND(LEN(A.Body), -3)
