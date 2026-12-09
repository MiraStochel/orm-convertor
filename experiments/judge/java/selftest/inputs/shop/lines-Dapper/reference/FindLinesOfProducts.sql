SELECT ol.LineNumber, ol.Description
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.ProductId IN @ids
