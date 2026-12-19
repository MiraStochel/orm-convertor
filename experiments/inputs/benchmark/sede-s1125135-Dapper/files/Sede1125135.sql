SELECT 
  Date AS [Dates],
  SUM(CASE WHEN PostTypeId = 1 THEN 1 ELSE 0 END) AS [Questions],
  SUM(CASE WHEN PostTypeId = 2 THEN 1 ELSE 0 END) AS [Answers]
FROM
(
  SELECT
    YEAR(CreationDate) AS [Date],
    PostTypeId
  FROM
    {{schema}}.Posts
  WHERE
    PostTypeId = 1 or PostTypeId = 2
) AS Sel
GROUP BY
  Date
ORDER BY
  Date DESC
