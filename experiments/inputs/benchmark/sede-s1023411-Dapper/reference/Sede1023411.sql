WITH  Raw AS (
  SELECT
    DATEADD(dd,
      7 * FLOOR(DATEDIFF(day, '1970-01-05', CreationDate) / 7),
      '1970-01-05') AS PostWeek,
    Id
  FROM {{schema}}.Posts
  WHERE Id IN (
    SELECT MIN(Id) FROM {{schema}}.Posts GROUP BY OwnerUserId
  )
)
SELECT
  PostWeek,
  COUNT(*) AS Count
FROM Raw
GROUP BY PostWeek
ORDER BY PostWeek;
