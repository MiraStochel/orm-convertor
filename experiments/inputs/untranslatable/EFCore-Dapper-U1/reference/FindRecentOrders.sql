-- global query filter of ShopOrder (outside the input): CompanyId = tenant, the tenant of the run is 1
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE o.CompanyId = 1
  AND o.PlacedAt >= @since
