SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE DATEPART(iso_week, o.PlacedAt) = @week
