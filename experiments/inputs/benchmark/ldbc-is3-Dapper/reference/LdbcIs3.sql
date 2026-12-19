SELECT f.Id AS PersonId, f.FirstName, f.LastName, k.CreationDate AS FriendshipCreationDate
FROM {{schema}}.Person_knows_Person AS k
JOIN {{schema}}.Person AS f ON f.Id = k.Person2Id
WHERE k.Person1Id = @personId
ORDER BY k.CreationDate DESC, f.Id ASC
