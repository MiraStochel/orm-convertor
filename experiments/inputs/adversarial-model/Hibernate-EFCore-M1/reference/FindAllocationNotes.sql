SELECT a.CompanyId, a.OrderId, a.LineNumber, STRING_AGG(a.Notes, N'; ') WITHIN GROUP (ORDER BY a.AllocationId) FROM {{schema}}.ShopOrderLineAllocations a GROUP BY a.CompanyId, a.OrderId, a.LineNumber
