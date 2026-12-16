SELECT o.OrderId, c.Name
FROM {{schema}}.Orders AS o
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt = CAST(@placedAt AS datetime2(7))
