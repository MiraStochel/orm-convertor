SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
FROM {{schema}}.ShopShipments AS s
WHERE s.CompanyId = @companyId AND s.OrderId = @orderId
