SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0 AND p.UnitPrice > @minPrice
