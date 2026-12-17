SELECT c.CustomerId, c.Name
FROM {{schema}}.Customers AS c
WHERE c.City = @city
