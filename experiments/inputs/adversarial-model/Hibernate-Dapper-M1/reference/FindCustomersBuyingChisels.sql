SELECT DISTINCT c.CustomerId, c.Name
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
INNER JOIN {{schema}}.OrderLines AS l ON l.OrderId = o.OrderId
INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
WHERE p.Name = N'Chisel'
