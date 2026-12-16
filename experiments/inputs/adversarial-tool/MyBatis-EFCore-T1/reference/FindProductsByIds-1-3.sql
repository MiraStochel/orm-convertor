SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts p
WHERE p.ProductId IN (1, 3)
