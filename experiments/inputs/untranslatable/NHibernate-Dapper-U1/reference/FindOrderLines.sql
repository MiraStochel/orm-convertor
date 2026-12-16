SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
FROM {{schema}}.ShopOrderLines AS l
WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
