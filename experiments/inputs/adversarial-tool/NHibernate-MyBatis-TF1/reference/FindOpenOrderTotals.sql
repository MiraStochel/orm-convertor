SELECT c.Name, SUM(o.Amount) AS Total
FROM {{schema}}.ShopCustomers AS c
JOIN {{schema}}.ShopOrders AS o ON o.CustomerId = c.CustomerId AND o.IsCancelled = 0
GROUP BY c.Name
