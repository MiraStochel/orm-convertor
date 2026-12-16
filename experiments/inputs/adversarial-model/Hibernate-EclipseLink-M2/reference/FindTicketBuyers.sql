SELECT t.TicketId, m.FullName
FROM {{schema}}.Tickets AS t
LEFT JOIN {{schema}}.Members AS m ON m.MemberId = t.MemberId
