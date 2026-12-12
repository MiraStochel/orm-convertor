SELECT c.Name AS Name, COALESCE(o.PlacedAt, '2024-12-24 18:30') AS LastOrderAt
FROM {{schema}}.ShopCustomers AS c
LEFT JOIN {{schema}}.ShopOrders AS o ON o.CustomerId = c.CustomerId AND o.PlacedAt > '2025-01-01'
