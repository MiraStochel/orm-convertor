SELECT * FROM {{schema}}.ShopOrderLines AS ol WHERE (ol.Quantity > 5 OR ol.UnitPrice >= 100.5) AND NOT (ol.ProductId = 3)
