SELECT TOP (20) p.Id AS OtherPersonId, p.FirstName AS OtherPersonFirstName, p.LastName AS OtherPersonLastName,
       COUNT(DISTINCT CASE WHEN mc.Name = @countryXName THEN m.Id END) AS XCount,
       COUNT(DISTINCT CASE WHEN mc.Name = @countryYName THEN m.Id END) AS YCount,
       COUNT(DISTINCT m.Id) AS MessageCount
FROM {{schema}}.Person AS p
JOIN {{schema}}.Place AS ci ON ci.Id = p.LocationCityId
JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id
JOIN {{schema}}.Place AS mc ON mc.Id = m.LocationCountryId
WHERE p.Id <> @personId
  AND (p.Id IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId)
       OR p.Id IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = @personId))
  AND co.Name <> @countryXName AND co.Name <> @countryYName
  AND (mc.Name = @countryXName OR mc.Name = @countryYName)
  AND m.CreationDate >= @startDate AND m.CreationDate < @endDate
GROUP BY p.Id, p.FirstName, p.LastName
HAVING COUNT(DISTINCT CASE WHEN mc.Name = @countryXName THEN m.Id END) > 0
   AND COUNT(DISTINCT CASE WHEN mc.Name = @countryYName THEN m.Id END) > 0
ORDER BY MessageCount DESC, p.Id ASC
