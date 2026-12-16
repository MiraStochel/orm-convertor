SELECT DISTINCT c.CustomerId, c.Name
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Invoices AS o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000
