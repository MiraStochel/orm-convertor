SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice < @maxPrice
ORDER BY p.ProductId
