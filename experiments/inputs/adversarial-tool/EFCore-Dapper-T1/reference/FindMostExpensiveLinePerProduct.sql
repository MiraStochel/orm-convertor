SELECT r.CompanyId, r.OrderId, r.LineNumber, r.ProductId, r.Description, r.Quantity, r.UnitPrice
FROM (SELECT ol.*, ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.UnitPrice DESC, ol.CompanyId, ol.OrderId) AS rn
      FROM {{schema}}.ShopOrderLines AS ol) AS r
WHERE r.rn = 1
