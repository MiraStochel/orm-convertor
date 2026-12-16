SELECT p.ProductId, CONCAT(p.ProductName, ' #', CAST(p.ProductId AS VARCHAR(MAX)))
FROM {{schema}}.ShopProducts AS p
