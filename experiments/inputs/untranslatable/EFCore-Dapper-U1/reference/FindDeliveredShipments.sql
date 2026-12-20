-- ShipmentStatus (outside the input): Pending = 7, Packed = 12, Shipped = 19, Delivered = 26, Returned = 33
SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
FROM {{schema}}.ShopShipments AS s
WHERE s.Status = 26
