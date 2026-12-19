SELECT YEAR(m.CreationDate) AS MessageYear,
       CASE WHEN m.ParentMessageId IS NULL THEN 0 ELSE 1 END AS IsComment,
       CASE WHEN m.Length < 40 THEN 0 WHEN m.Length < 80 THEN 1 WHEN m.Length < 160 THEN 2 ELSE 3 END AS LengthCategory,
       COUNT(*) AS MessageCount,
       AVG(1.0 * m.Length) AS AverageMessageLength,
       SUM(CAST(m.Length AS BIGINT)) AS SumMessageLength,
       1.0 * COUNT(*) / (SELECT COUNT(*) FROM {{schema}}.Message AS a WHERE a.CreationDate < @datetime) AS PercentageOfMessages
FROM {{schema}}.Message AS m
WHERE m.CreationDate < @datetime
  AND m.Content IS NOT NULL
GROUP BY YEAR(m.CreationDate),
         CASE WHEN m.ParentMessageId IS NULL THEN 0 ELSE 1 END,
         CASE WHEN m.Length < 40 THEN 0 WHEN m.Length < 80 THEN 1 WHEN m.Length < 160 THEN 2 ELSE 3 END
ORDER BY MessageYear DESC, IsComment ASC, LengthCategory ASC
