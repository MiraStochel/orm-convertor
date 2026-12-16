select ol.LineNumber as LineNumber, ol.Quantity as Quantity
from ShopOrderLine ol
where ol.Quantity >= (select avg(x.Quantity) from ShopOrderLine x)
