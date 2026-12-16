SELECT DISTINCT m.MemberId, m.FullName
FROM {{schema}}.Tickets AS t
INNER JOIN {{schema}}.Members AS m ON m.MemberId = t.MemberId
WHERE t.Seats >= 2
