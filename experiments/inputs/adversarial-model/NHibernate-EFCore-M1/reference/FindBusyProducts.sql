SELECT ol.ProductId FROM {{schema}}.ShopOrderLines ol GROUP BY ol.ProductId HAVING AVG(ol.Quantity) > 5
