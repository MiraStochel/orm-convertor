SELECT o.CompanyId, o.OrderId,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLineAllocations AS a
        WHERE a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId) AS Allocations
FROM {{schema}}.ShopOrders AS o
