SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customer AS c
WHERE c.Address IN (SELECT a.AddressId
                    FROM {{schema}}.Address AS a
                    INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
                    WHERE co.IsoCode = 'CZ')
