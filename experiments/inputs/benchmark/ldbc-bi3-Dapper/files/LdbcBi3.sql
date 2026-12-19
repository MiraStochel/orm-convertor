SELECT TOP (20) f.Id AS ForumId, f.Title AS ForumTitle, f.CreationDate AS ForumCreationDate,
       f.ModeratorPersonId AS PersonId, COUNT(DISTINCT m.Id) AS MessageCount
FROM {{schema}}.Place AS co
JOIN {{schema}}.Place AS ci ON ci.PartOfPlaceId = co.Id
JOIN {{schema}}.Person AS p ON p.LocationCityId = ci.Id
JOIN {{schema}}.Forum AS f ON f.ModeratorPersonId = p.Id
JOIN {{schema}}.Message AS m ON m.ContainerForumId = f.Id
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
JOIN {{schema}}.TagClass AS tc ON tc.Id = t.TypeTagClassId
WHERE co.Name = @country AND tc.Name = @tagClass
GROUP BY f.Id, f.Title, f.CreationDate, f.ModeratorPersonId
ORDER BY MessageCount DESC, f.Id ASC
