SELECT TOP (10) t.Name AS TagName, COUNT(DISTINCT m.Id) AS PostCount
FROM {{schema}}.Person_knows_Person AS k
JOIN {{schema}}.Message AS m ON m.CreatorPersonId = k.Person2Id
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
WHERE k.Person1Id = @personId
  AND m.ParentMessageId IS NULL
  AND m.CreationDate >= @startDate AND m.CreationDate < @endDate
  AND NOT EXISTS (
      SELECT o.Id
      FROM {{schema}}.Person_knows_Person AS k2
      JOIN {{schema}}.Message AS o ON o.CreatorPersonId = k2.Person2Id
      JOIN {{schema}}.Message_hasTag_Tag AS ot ON ot.MessageId = o.Id
      WHERE k2.Person1Id = @personId
        AND o.ParentMessageId IS NULL
        AND o.CreationDate < @startDate
        AND ot.TagId = t.Id)
GROUP BY t.Name
ORDER BY PostCount DESC, t.Name ASC
