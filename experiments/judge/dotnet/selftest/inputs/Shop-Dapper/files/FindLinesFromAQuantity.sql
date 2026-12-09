SELECT ol.LineNumber AS LineNumber, ol.Description AS Description, ol.Quantity AS Quantity
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity >= @minQuantity
ORDER BY ol.LineNumber
