SELECT p.ProductId, CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
FROM {{schema}}.ShopProducts AS p
