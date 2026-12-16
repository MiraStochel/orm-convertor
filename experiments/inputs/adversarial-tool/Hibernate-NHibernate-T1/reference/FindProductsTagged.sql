SELECT DISTINCT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
JOIN {{schema}}.ShopProductTags AS t ON t.ProductId = p.ProductId
WHERE p.IsDiscontinued = 0 AND t.Tag = @tag
