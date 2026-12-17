SELECT s.ShipmentId, o.CompanyId, o.OrderId, o.PlacedBy
FROM {{schema}}.ShopShipments AS s
JOIN {{schema}}.ShopOrders AS o ON o.CompanyId = s.CompanyRef AND o.OrderId = s.OrderRef
