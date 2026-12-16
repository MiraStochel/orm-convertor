SELECT ol.LineNumber, ol.Quantity FROM {{schema}}.ShopOrderLines ol WHERE ol.Quantity >= (SELECT AVG(x.Quantity) FROM {{schema}}.ShopOrderLines x)
