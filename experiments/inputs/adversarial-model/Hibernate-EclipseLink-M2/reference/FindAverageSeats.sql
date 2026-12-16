SELECT e.EventId, AVG(CAST(t.Seats AS float)) AS AverageSeats
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
GROUP BY e.EventId
