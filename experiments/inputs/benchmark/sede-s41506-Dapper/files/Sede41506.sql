WITH  TotalAnswers AS (
    SELECT Cast(Count(*) AS FLOAT) AS Count
    FROM {{schema}}.Posts
    WHERE PostTypeId = 2
      AND CommunityOwnedDate IS NULL
)
SELECT
  a.Authors AS [Authors],
  Count(*) AS [Answers],
  Round(Count(*) / (SELECT Count FROM TotalAnswers) * 100, 1) As [Percent]
FROM (
    SELECT
      PostId, Count(DISTINCT UserId) As [Authors]
    FROM {{schema}}.PostHistory
    WHERE PostHistoryTypeId = 5
       OR PostHistoryTypeId = 2
    GROUP BY PostId
  ) AS a
INNER JOIN {{schema}}.Posts p ON p.Id = a.PostId
WHERE p.PostTypeId = 2
  AND p.CommunityOwnedDate IS NULL
GROUP BY a.Authors
ORDER BY Authors
