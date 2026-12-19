SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
       m.Id AS MessageId, COALESCE(m.Content, m.ImageFile) AS MessageContent,
       m.CreationDate AS MessageCreationDate
FROM {{schema}}.Person_knows_Person AS k
JOIN {{schema}}.Person AS f ON f.Id = k.Person2Id
JOIN {{schema}}.Message AS m ON m.CreatorPersonId = f.Id
WHERE k.Person1Id = @personId AND m.CreationDate < @maxDate
ORDER BY m.CreationDate DESC, m.Id ASC
