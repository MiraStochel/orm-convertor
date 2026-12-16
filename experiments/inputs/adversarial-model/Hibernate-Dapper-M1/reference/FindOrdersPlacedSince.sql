SELECT o.OrderId, o.Total
FROM {{schema}}.Orders AS o
WHERE o.PlacedAt >= CAST(@since AS datetime2(7))
