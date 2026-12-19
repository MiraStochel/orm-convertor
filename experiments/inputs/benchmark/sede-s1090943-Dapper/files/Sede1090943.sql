WITH  Raw AS (
  SELECT
    LAG(CreationDate) OVER (ORDER BY CreationDate) AS PrevCrDate,
    Id,
    CreationDate
  FROM {{schema}}.Posts
  WHERE PostTypeId = 6
)
SELECT
  SUM(
    CASE
      WHEN
        PrevCrDate IS NULL
        OR
        DATEDIFF(day, PrevCrDate, CreationDate) > 30
      THEN
        1
      ELSE 0
    END
  ) OVER (
    ORDER BY CreationDate ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
  ) AS ElectionId,
  Raw.Id AS PostId,
  CreationDate
FROM Raw
ORDER BY CreationDate
