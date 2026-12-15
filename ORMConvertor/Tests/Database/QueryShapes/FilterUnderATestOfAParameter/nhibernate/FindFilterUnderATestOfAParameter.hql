from ShopOrderLine ol where (:minQuantity is null or ol.Quantity >= :minQuantity) and (:productId is null or ol.ProductId = :productId)
