SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= 200
