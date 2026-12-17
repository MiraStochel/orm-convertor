SELECT p.CompanyId, p.PurchaseId, p.Total
FROM {{schema}}.ShopPurchases AS p
WHERE p.State = @state
