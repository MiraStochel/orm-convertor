-- NHibernate 5.7.0 reads decimal / int as Int32 (half to even)
SELECT p.ProductId, CAST(CASE WHEN p.UnitPrice / 4 - FLOOR(p.UnitPrice / 4) = 0.5 AND FLOOR(p.UnitPrice / 4) % 2 = 0 THEN FLOOR(p.UnitPrice / 4) ELSE ROUND(p.UnitPrice / 4, 0) END AS INT) AS Installment
FROM {{schema}}.ShopProducts AS p
