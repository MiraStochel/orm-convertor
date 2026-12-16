SELECT m.MemberId, m.FullName
FROM {{schema}}.Members AS m
WHERE m.City = N'Plzeň'
