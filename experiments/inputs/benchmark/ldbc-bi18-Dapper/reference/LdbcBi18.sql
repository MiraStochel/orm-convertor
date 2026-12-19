SELECT TOP (20) k1.Person1Id AS Person1Id, k2.Person2Id AS Person2Id, COUNT(DISTINCT k1.Person2Id) AS MutualFriendCount
FROM {{schema}}.Tag AS t
JOIN {{schema}}.Person_hasInterest_Tag AS i1 ON i1.TagId = t.Id
JOIN {{schema}}.Person_knows_Person AS k1 ON k1.Person1Id = i1.PersonId
JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
JOIN {{schema}}.Person_hasInterest_Tag AS i2 ON i2.PersonId = k2.Person2Id AND i2.TagId = t.Id
WHERE t.Name = @tag
  AND k2.Person2Id <> k1.Person1Id
  AND NOT EXISTS (
      SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k3
      WHERE k3.Person1Id = k1.Person1Id AND k3.Person2Id = k2.Person2Id)
GROUP BY k1.Person1Id, k2.Person2Id
ORDER BY MutualFriendCount DESC, k1.Person1Id ASC, k2.Person2Id ASC
