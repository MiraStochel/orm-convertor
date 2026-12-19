SELECT TOP (20) p.Id AS FriendId, p.LastName AS FriendLastName,
       CASE
           WHEN p.Id IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId) THEN 1
           WHEN p.Id IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                         JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                         WHERE k1.Person1Id = @personId) THEN 2
           ELSE 3
       END AS DistanceFromPerson,
       p.Birthday AS FriendBirthday, p.CreationDate AS FriendCreationDate, p.Gender AS FriendGender,
       p.BrowserUsed AS FriendBrowserUsed, p.LocationIp AS FriendLocationIp, c.Name AS FriendCityName,
       (SELECT STRING_AGG(e.Email, ';') FROM {{schema}}.Person_email_EmailAddress AS e WHERE e.PersonId = p.Id) AS FriendEmails,
       (SELECT STRING_AGG(sl.Language, ';') FROM {{schema}}.Person_speaks_Language AS sl WHERE sl.PersonId = p.Id) AS FriendLanguages,
       (SELECT STRING_AGG(u.Name + ',' + CAST(su.ClassYear AS NVARCHAR(MAX)) + ',' + uc.Name, ';')
        FROM {{schema}}.Person_studyAt_University AS su
        JOIN {{schema}}.Organisation AS u ON u.Id = su.UniversityId
        JOIN {{schema}}.Place AS uc ON uc.Id = u.LocationPlaceId
        WHERE su.PersonId = p.Id) AS FriendUniversities,
       (SELECT STRING_AGG(o.Name + ',' + CAST(wa.WorkFrom AS NVARCHAR(MAX)) + ',' + oc.Name, ';')
        FROM {{schema}}.Person_workAt_Company AS wa
        JOIN {{schema}}.Organisation AS o ON o.Id = wa.CompanyId
        JOIN {{schema}}.Place AS oc ON oc.Id = o.LocationPlaceId
        WHERE wa.PersonId = p.Id) AS FriendCompanies
FROM {{schema}}.Person AS p
JOIN {{schema}}.Place AS c ON c.Id = p.LocationCityId
WHERE p.FirstName = @firstName
  AND p.Id <> @personId
  AND (p.Id IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId)
       OR p.Id IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = @personId)
       OR p.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                   WHERE k1.Person1Id = @personId))
ORDER BY DistanceFromPerson ASC, p.LastName ASC, p.Id ASC
