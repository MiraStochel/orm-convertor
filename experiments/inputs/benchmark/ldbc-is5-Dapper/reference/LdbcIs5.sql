SELECT p.Id AS PersonId, p.FirstName, p.LastName
FROM {{schema}}.Message AS m
JOIN {{schema}}.Person AS p ON p.Id = m.CreatorPersonId
WHERE m.Id = @messageId
