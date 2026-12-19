SELECT TOP (10) ot.Name AS OtherTagName, COUNT(DISTINCT m.Id) AS PostCount
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
JOIN {{schema}}.Message_hasTag_Tag AS mo ON mo.MessageId = m.Id
JOIN {{schema}}.Tag AS ot ON ot.Id = mo.TagId
WHERE t.Name = @tagName
  AND ot.Id <> t.Id
  AND m.ParentMessageId IS NULL
  AND m.CreatorPersonId <> @personId
  AND (m.CreatorPersonId IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId)
       OR m.CreatorPersonId IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                                JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                                WHERE k1.Person1Id = @personId))
GROUP BY ot.Name
ORDER BY PostCount DESC, ot.Name ASC
