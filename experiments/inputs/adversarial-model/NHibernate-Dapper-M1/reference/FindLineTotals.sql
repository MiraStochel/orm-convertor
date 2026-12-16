-- NHibernate 5.7.0 reads the product as Int32 (Convert.ToInt32: half to even)
SELECT ol.LineNumber, CAST(CASE WHEN ol.Quantity * ol.UnitPrice - FLOOR(ol.Quantity * ol.UnitPrice) = 0.5 AND FLOOR(ol.Quantity * ol.UnitPrice) % 2 = 0 THEN FLOOR(ol.Quantity * ol.UnitPrice) ELSE ROUND(ol.Quantity * ol.UnitPrice, 0) END AS INT) AS Total
FROM {{schema}}.ShopOrderLines AS ol
