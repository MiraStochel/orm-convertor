SELECT c.CustomerId AS CustomerId, latest.CompanyId AS CompanyId, latest.OrderId AS OrderId
FROM {{schema}}.ShopCustomers AS c
OUTER APPLY (SELECT TOP (1) o.CompanyId AS CompanyId, o.OrderId AS OrderId
             FROM {{schema}}.ShopOrders AS o
             WHERE o.CustomerId = c.CustomerId AND o.IsCancelled = 0
             ORDER BY o.PlacedAt DESC) AS latest
WHERE c.CustomerId < 3
