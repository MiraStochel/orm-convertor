SELECT e.EventId, e.Title, e.StartsAt, e.Capacity
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
