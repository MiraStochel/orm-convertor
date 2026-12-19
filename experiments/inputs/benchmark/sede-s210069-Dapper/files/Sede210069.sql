SELECT  AVG(Q.Score) AS QuestionScore,
       AVG(A.Score) AS AnswerScore,
       AVG(A.Score) + STDEV(A.Score) AS PlusOneSigma,
       AVG(A.Score) - STDEV(A.Score) AS MinusOneSigma
FROM {{schema}}.Posts A INNER JOIN {{schema}}.Posts Q ON A.ParentId = Q.Id
WHERE A.PostTypeId = 2 AND
      Q.Score <= 100
GROUP BY SIGN(Q.Score)*ROUND(SQRT(ABS(Q.Score)*10), 0) ORDER BY SIGN(Q.Score)*ROUND(SQRT(ABS(Q.Score)*10), 0)
