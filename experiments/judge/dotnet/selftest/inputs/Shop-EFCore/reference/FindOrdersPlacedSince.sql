SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId
FROM {{schema}}.ShopOrders AS o
WHERE o.PlacedAt >= @since AND o.CustomerId IN @customerIds
