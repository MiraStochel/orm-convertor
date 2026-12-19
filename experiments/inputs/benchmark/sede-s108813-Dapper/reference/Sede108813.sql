SELECT  COUNT(*) AS [Count],
       SUM(Score) as [Sum],
       SUM(FavoriteCount) as FavoriteCount,
       CAST(SUM(Score) AS decimal) / COUNT(*) AS AverageScore,
       CAST(SUM(FavoriteCount) AS decimal) / COUNT(*) AS AverageFavoriteCount,
       CASE WHEN BODY LIKE '%?%' OR Title Like '%?%' THEN 1 ELSE 0 END AS QuestionMark
FROM {{schema}}.Posts
WHERE PostTypeId = 1
GROUP BY CASE WHEN BODY LIKE '%?%' OR Title Like '%?%' THEN 1 ELSE 0 END
