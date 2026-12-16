SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
