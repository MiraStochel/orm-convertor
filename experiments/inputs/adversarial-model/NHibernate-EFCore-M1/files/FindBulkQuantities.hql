select p.ProductId as ProductId,
       (select sum(ol.Quantity) from ShopOrderLine ol where ol.ProductId = p.ProductId and ol.Quantity > 10) as BulkQuantity
from ShopProduct p
