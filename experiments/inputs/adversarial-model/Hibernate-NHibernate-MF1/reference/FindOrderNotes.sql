SELECT o.CompanyId, o.OrderId, n.Text
FROM {{schema}}.ShopOrders AS o
JOIN {{schema}}.ShopOrderNotes AS n ON n.CompanyId = o.CompanyId AND n.OrderId = o.OrderId
