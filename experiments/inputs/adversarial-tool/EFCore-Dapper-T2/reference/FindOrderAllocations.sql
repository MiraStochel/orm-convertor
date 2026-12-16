SELECT o.CompanyId, o.OrderId, a.AllocationId, a.AllocatedQuantity
FROM {{schema}}.ShopOrders AS o
LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
  ON a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId
