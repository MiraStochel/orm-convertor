SELECT c.Name, (SELECT COUNT(*) FROM {{schema}}.ShopOrders AS o WHERE o.CustomerId = c.CustomerId) AS OrderCount
FROM {{schema}}.ShopCustomers AS c
