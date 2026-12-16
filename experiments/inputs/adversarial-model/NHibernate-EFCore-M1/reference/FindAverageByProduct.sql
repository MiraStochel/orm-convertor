SELECT ol.ProductId, AVG(ol.Quantity) FROM {{schema}}.ShopOrderLines ol GROUP BY ol.ProductId
