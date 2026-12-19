SELECT COUNT(*) AS TriangleCount
FROM {{schema}}.Person_knows_Person AS kab
JOIN {{schema}}.Person_knows_Person AS kbc ON kbc.Person1Id = kab.Person2Id
JOIN {{schema}}.Person_knows_Person AS kca ON kca.Person1Id = kbc.Person2Id AND kca.Person2Id = kab.Person1Id
JOIN {{schema}}.Person AS a ON a.Id = kab.Person1Id
JOIN {{schema}}.Person AS b ON b.Id = kbc.Person1Id
JOIN {{schema}}.Person AS c ON c.Id = kca.Person1Id
JOIN {{schema}}.Place AS ca ON ca.Id = a.LocationCityId
JOIN {{schema}}.Place AS cb ON cb.Id = b.LocationCityId
JOIN {{schema}}.Place AS cc ON cc.Id = c.LocationCityId
JOIN {{schema}}.Place AS co ON co.Id = ca.PartOfPlaceId
WHERE co.Name = @country
  AND cb.PartOfPlaceId = co.Id AND cc.PartOfPlaceId = co.Id
  AND a.Id < b.Id AND b.Id < c.Id
  AND kab.CreationDate >= @startDate AND kab.CreationDate <= @endDate
  AND kbc.CreationDate >= @startDate AND kbc.CreationDate <= @endDate
  AND kca.CreationDate >= @startDate AND kca.CreationDate <= @endDate
