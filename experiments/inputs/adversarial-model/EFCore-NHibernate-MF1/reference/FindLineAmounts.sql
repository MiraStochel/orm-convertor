SELECT o.OrderId, o.[Unit Price] * o.Quantity AS Amount
FROM {{schema}}.[Order] AS o
