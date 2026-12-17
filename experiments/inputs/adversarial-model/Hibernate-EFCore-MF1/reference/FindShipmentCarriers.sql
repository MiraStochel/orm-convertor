SELECT s.ShipmentId, c.Name AS CarrierName
FROM {{schema}}.ShopShipments AS s
JOIN {{schema}}.ShopCarriers AS c ON c.CarrierId = s.Carrier_CarrierId
