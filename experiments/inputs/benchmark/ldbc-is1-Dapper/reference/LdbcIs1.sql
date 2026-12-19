SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
       p.LocationCityId AS CityId, p.Gender, p.CreationDate
FROM {{schema}}.Person AS p
WHERE p.Id = @personId
