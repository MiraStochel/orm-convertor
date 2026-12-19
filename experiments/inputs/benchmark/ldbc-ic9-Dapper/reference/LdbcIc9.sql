SELECT TOP (20) p.Id AS OtherPersonId, p.FirstName AS OtherPersonFirstName, p.LastName AS OtherPersonLastName,
       m.Id AS MessageId, COALESCE(m.Content, m.ImageFile) AS MessageContent,
       m.CreationDate AS MessageCreationDate
FROM {{schema}}.Message AS m
JOIN {{schema}}.Person AS p ON p.Id = m.CreatorPersonId
WHERE m.CreationDate < @maxDate
  AND p.Id <> @personId
  AND (p.Id IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId)
       OR p.Id IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = @personId))
ORDER BY m.CreationDate DESC, m.Id ASC
