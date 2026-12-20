SELECT  TOP 50000
    Users.Id,
    DisplayName,
    Reputation,
    Count(Posts.Id) AS Answers,
    AVG(Log(0.5 * (
      ((CAST(Score AS float) + 1.0) + 1.0) + 
      ABS((CAST(Score AS float) + 1.0) - 1.0)
    ))) * Count(Score) / (Count(Score) + 5) AS LogAverageAnswerScore
FROM {{schema}}.Posts
    INNER JOIN {{schema}}.Users ON Users.Id = OwnerUserId
WHERE PostTypeId = 2
GROUP BY Users.Id, DisplayName, Reputation
ORDER BY LogAverageAnswerScore DESC
