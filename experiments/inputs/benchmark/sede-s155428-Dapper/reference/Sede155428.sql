SELECT  Score, COUNT(Score) AS count

FROM {{schema}}.Posts

GROUP BY Score ORDER BY Score
