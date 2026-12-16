-- NHibernate 5.7.0 reads sum(int x decimal) as Int64 (Convert.ToInt64: half to even)
SELECT x.CompanyId, x.OrderId, CAST(CASE WHEN x.Total - FLOOR(x.Total) = 0.5 AND FLOOR(x.Total) % 2 = 0 THEN FLOOR(x.Total) ELSE ROUND(x.Total, 0) END AS BIGINT) AS Total
FROM (SELECT ol.CompanyId, ol.OrderId, CAST(SUM(ol.Quantity * ol.UnitPrice) AS DECIMAL(19, 4)) AS Total
      FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.CompanyId, ol.OrderId) AS x
