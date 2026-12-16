SELECT TOP (1) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
ORDER BY o.IsCancelled DESC, o.PlacedAt DESC
