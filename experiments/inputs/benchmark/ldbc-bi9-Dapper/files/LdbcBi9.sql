SELECT TOP (100) p.Id AS PersonId, p.FirstName AS PersonFirstName, p.LastName AS PersonLastName,
       COUNT(DISTINCT r.Id) AS ThreadCount, COUNT(DISTINCT m.Id) AS MessageCount
FROM {{schema}}.Person AS p
JOIN {{schema}}.Message AS r ON r.CreatorPersonId = p.Id
JOIN {{schema}}.Message AS m ON m.RootPostId = r.Id
WHERE r.ParentMessageId IS NULL
  AND r.CreationDate >= @startDate AND r.CreationDate <= @endDate
  AND m.CreationDate >= @startDate AND m.CreationDate <= @endDate
GROUP BY p.Id, p.FirstName, p.LastName
ORDER BY MessageCount DESC, p.Id ASC
