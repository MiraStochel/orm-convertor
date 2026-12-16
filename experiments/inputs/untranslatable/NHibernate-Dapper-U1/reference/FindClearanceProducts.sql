-- named query "ShopProduct.Clearance" (outside the input):
-- from ShopProduct p where p.IsDiscontinued = true and p.UnitPrice <= :maxPrice
--   and exists (from ShopOrderLine l where l.ProductId = p.ProductId)
SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 1
  AND p.UnitPrice <= @maxPrice
  AND EXISTS (SELECT 1 FROM {{schema}}.ShopOrderLines AS l WHERE l.ProductId = p.ProductId)
