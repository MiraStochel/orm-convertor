-- the caller passes ctx.ShopOrders, under the global query filter of ShopOrder (CompanyId = tenant 2)
SELECT TOP (@count) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE o.CompanyId = 2
  AND o.IsCancelled = 0
ORDER BY o.PlacedAt
