WITH  Monica AS (
  SELECT SUM(Reputation) AS Monica
  FROM {{schema}}.Users
  WHERE LOWER(DisplayName) LIKE '%monica%'
),
SumRep AS (
  SELECT SUM(Reputation) AS SumRep
  FROM {{schema}}.Users
)
SELECT Monica.Monica, SumRep.SumRep, 100.0 * Monica.Monica / SumRep.SumRep AS Pct
FROM Monica, SumRep;
