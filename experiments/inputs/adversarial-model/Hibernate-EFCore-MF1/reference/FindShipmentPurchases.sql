SELECT s.ShipmentId, p.CompanyId, p.PurchaseId, p.Total
FROM {{schema}}.ShopShipments AS s
JOIN {{schema}}.ShopPurchases AS p ON p.CompanyId = s.CompanyRef AND p.PurchaseId = s.PurchaseRef
