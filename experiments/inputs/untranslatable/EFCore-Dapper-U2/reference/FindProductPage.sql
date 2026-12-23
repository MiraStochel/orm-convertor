SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
ORDER BY p.ProductName, p.ProductId
OFFSET (@page - 1) * @size ROWS FETCH NEXT @size + 1 ROWS ONLY
