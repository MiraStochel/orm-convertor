SELECT o.OrderId, c.Name AS BuyerName
FROM {{schema}}.Orders AS o
LEFT JOIN {{schema}}.Customers AS c ON c.CustomerId = o.BuyerCustomerId
