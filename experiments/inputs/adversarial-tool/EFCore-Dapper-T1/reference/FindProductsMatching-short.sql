SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
WHERE 1 = 0
