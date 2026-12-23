-- filter "tenant" enabled outside the input for every session of the application; the tenant of the run is company 2
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE o.CompanyId = 2
  AND o.PlacedAt >= @since
