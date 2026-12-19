WITH  Rankings AS (
SELECT Id, Ranking = ROW_NUMBER() OVER(ORDER BY Reputation DESC)
FROM {{schema}}.Users
)
,Counts AS (
SELECT Count = COUNT(*)
FROM {{schema}}.Users
WHERE Reputation > 100
)
SELECT Id, Ranking, (
SELECT Reputation
FROM {{schema}}.Users
WHERE Id = @UserId
)as Reputation, CAST(Ranking AS decimal(10, 5)) / (SELECT Count FROM Counts) AS Percentile
FROM Rankings
WHERE Id = @UserId
