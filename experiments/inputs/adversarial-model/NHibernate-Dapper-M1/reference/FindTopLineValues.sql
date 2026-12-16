-- NHibernate 5.7.0 reads max(int x decimal) as Int32 (half to even)
SELECT x.ProductId, CAST(CASE WHEN x.TopLineValue - FLOOR(x.TopLineValue) = 0.5 AND FLOOR(x.TopLineValue) % 2 = 0 THEN FLOOR(x.TopLineValue) ELSE ROUND(x.TopLineValue, 0) END AS INT) AS TopLineValue
FROM (SELECT ol.ProductId, CAST(MAX(ol.Quantity * ol.UnitPrice) AS DECIMAL(19, 4)) AS TopLineValue
      FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.ProductId) AS x
