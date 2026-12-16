SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE @pattern
