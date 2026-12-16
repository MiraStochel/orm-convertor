SELECT ol.ProductId, COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
