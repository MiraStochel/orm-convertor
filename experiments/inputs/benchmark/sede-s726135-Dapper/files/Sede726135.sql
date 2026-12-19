WITH  Raw AS (
  SELECT DATEDIFF(day, Posts.CreationDate, Votes.CreationDate) AS days
  FROM {{schema}}.Posts, {{schema}}.Votes
  WHERE
    Votes.PostId = Posts.Id
    AND
    Votes.VoteTypeId = 1
),
--SELECT AVG(days) FROM Raw
/*
SELECT days, LOG(1.0 * COUNT(*)) / LOG(10.0) AS logN
FROM Raw
GROUP BY days
ORDER BY days
*/
Raw2 AS (
  SELECT
    days,
    COUNT(*) AS N
  FROM Raw
  GROUP BY days
)
SELECT
  days,
  N,
  SUM(N) OVER (ORDER BY days ROWS UNBOUNDED PRECEDING) AS RunningTotal
FROM Raw2
