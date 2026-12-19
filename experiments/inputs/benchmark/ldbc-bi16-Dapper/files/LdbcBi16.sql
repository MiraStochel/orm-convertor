SELECT TOP (20) p.Id AS PersonId,
       COUNT(DISTINCT CASE WHEN t.Name = @tagA AND m.CreationDate >= @dateA AND m.CreationDate < @dateAEnd THEN m.Id END) AS MessageCountA,
       COUNT(DISTINCT CASE WHEN t.Name = @tagB AND m.CreationDate >= @dateB AND m.CreationDate < @dateBEnd THEN m.Id END) AS MessageCountB
FROM {{schema}}.Person AS p
JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
WHERE ((t.Name = @tagA AND m.CreationDate >= @dateA AND m.CreationDate < @dateAEnd)
       OR (t.Name = @tagB AND m.CreationDate >= @dateB AND m.CreationDate < @dateBEnd))
  AND (SELECT COUNT(DISTINCT k.Person2Id) FROM {{schema}}.Person_knows_Person AS k
       JOIN {{schema}}.Message AS fm ON fm.CreatorPersonId = k.Person2Id
       JOIN {{schema}}.Message_hasTag_Tag AS fmt ON fmt.MessageId = fm.Id
       JOIN {{schema}}.Tag AS ft ON ft.Id = fmt.TagId
       WHERE k.Person1Id = p.Id AND ft.Name = @tagA
         AND fm.CreationDate >= @dateA AND fm.CreationDate < @dateAEnd) <= @maxKnowsLimit
  AND (SELECT COUNT(DISTINCT k.Person2Id) FROM {{schema}}.Person_knows_Person AS k
       JOIN {{schema}}.Message AS fm ON fm.CreatorPersonId = k.Person2Id
       JOIN {{schema}}.Message_hasTag_Tag AS fmt ON fmt.MessageId = fm.Id
       JOIN {{schema}}.Tag AS ft ON ft.Id = fmt.TagId
       WHERE k.Person1Id = p.Id AND ft.Name = @tagB
         AND fm.CreationDate >= @dateB AND fm.CreationDate < @dateBEnd) <= @maxKnowsLimit
GROUP BY p.Id
HAVING COUNT(DISTINCT CASE WHEN t.Name = @tagA AND m.CreationDate >= @dateA AND m.CreationDate < @dateAEnd THEN m.Id END) > 0
   AND COUNT(DISTINCT CASE WHEN t.Name = @tagB AND m.CreationDate >= @dateB AND m.CreationDate < @dateBEnd THEN m.Id END) > 0
ORDER BY COUNT(DISTINCT CASE WHEN t.Name = @tagA AND m.CreationDate >= @dateA AND m.CreationDate < @dateAEnd THEN m.Id END)
         + COUNT(DISTINCT CASE WHEN t.Name = @tagB AND m.CreationDate >= @dateB AND m.CreationDate < @dateBEnd THEN m.Id END) DESC,
         p.Id ASC
