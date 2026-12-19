SELECT TOP (10) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
       2 * COUNT(DISTINCT CASE WHEN i.TagId IS NOT NULL THEN p.Id END) - COUNT(DISTINCT p.Id) AS CommonInterestScore,
       f.Gender AS PersonGender, city.Name AS PersonCityName
FROM {{schema}}.Person AS f
JOIN {{schema}}.Place AS city ON city.Id = f.LocationCityId
LEFT JOIN {{schema}}.Message AS p ON p.CreatorPersonId = f.Id AND p.ParentMessageId IS NULL
LEFT JOIN {{schema}}.Message_hasTag_Tag AS pt ON pt.MessageId = p.Id
LEFT JOIN {{schema}}.Person_hasInterest_Tag AS i ON i.TagId = pt.TagId AND i.PersonId = @personId
WHERE f.Id <> @personId
  AND f.Id IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
               JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
               WHERE k1.Person1Id = @personId)
  AND f.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId)
  AND ((MONTH(f.Birthday) = @month AND DAY(f.Birthday) >= 21)
       OR (MONTH(f.Birthday) = @nextMonth AND DAY(f.Birthday) < 22))
GROUP BY f.Id, f.FirstName, f.LastName, f.Gender, city.Name
ORDER BY CommonInterestScore DESC, f.Id ASC
