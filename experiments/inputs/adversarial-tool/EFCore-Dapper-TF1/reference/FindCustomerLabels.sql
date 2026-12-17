SELECT c.CustomerId, CONCAT(c.Name, N' (', c.City, N')') AS Label
FROM {{schema}}.Customers AS c
