select ol.ProductId as ProductId
from ShopOrderLine ol
group by ol.ProductId
having avg(ol.Quantity) > 5
