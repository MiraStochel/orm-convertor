SELECT TOP (2) WITH TIES ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
ORDER BY ol.UnitPrice ASC
