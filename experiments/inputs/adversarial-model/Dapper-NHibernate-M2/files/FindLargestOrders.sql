SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC
