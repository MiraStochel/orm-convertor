SELECT c.*
FROM {{schema}}.ShopCustomers AS c
INNER JOIN {{schema}}.ShopOrders AS o ON o.CustomerId = c.CustomerId
WHERE o.OrderId < 3
