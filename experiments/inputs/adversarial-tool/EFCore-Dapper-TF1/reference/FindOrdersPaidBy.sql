SELECT o.OrderId, o.Total
FROM {{schema}}.Orders AS o
JOIN {{schema}}.Customers AS c ON c.CustomerId = o.PayerCustomerId
WHERE c.Name = @name
