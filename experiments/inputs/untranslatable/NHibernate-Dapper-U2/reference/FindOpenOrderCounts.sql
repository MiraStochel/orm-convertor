SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
FROM {{schema}}.ShopOrders AS o
WHERE o.IsCancelled = 0
GROUP BY o.CustomerId
