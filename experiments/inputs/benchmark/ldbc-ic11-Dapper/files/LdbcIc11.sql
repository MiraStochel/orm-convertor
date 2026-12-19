SELECT TOP (10) p.Id AS OtherPersonId, p.FirstName AS OtherPersonFirstName, p.LastName AS OtherPersonLastName,
       o.Name AS CompanyName, w.WorkFrom AS WorkFrom
FROM {{schema}}.Person AS p
JOIN {{schema}}.Person_workAt_Company AS w ON w.PersonId = p.Id
JOIN {{schema}}.Organisation AS o ON o.Id = w.CompanyId
JOIN {{schema}}.Place AS co ON co.Id = o.LocationPlaceId
WHERE co.Name = @countryName
  AND w.WorkFrom < @workFromYear
  AND p.Id <> @personId
  AND (p.Id IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId)
       OR p.Id IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = @personId))
ORDER BY w.WorkFrom ASC, p.Id ASC, o.Name DESC
