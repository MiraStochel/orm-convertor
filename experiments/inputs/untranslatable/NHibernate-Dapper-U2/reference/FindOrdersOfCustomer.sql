SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE o.CustomerId = @customerId
ORDER BY o.PlacedAt
