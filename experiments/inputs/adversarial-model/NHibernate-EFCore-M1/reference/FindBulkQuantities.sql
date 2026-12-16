SELECT p.ProductId, (SELECT SUM(ol.Quantity) FROM {{schema}}.ShopOrderLines ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 10) FROM {{schema}}.ShopProducts p
