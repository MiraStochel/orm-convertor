-- ShipmentStatus (outside the input): Pending = 1, Packed = 2, Shipped = 3, Delivered = 4, Returned = 5
SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
FROM {{schema}}.ShopShipments AS s
WHERE s.Status = 4
