SELECT * FROM {{schema}}.ShopOrderLines AS ol WHERE (@minQuantity IS NULL OR ol.Quantity >= @minQuantity) AND (@productId IS NULL OR ol.ProductId = @productId)
