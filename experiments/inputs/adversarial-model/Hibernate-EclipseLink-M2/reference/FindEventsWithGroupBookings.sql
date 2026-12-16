SELECT DISTINCT e.EventId, e.Title, e.Capacity
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
