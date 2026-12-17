SELECT o.OrderId, o.Total
FROM {{schema}}.Orders AS o
WHERE o.State = 2
