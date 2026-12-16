SELECT p.PaymentId, p.OrderId, p.Amount
FROM {{schema}}.Payments AS p
WHERE p.OrderId = @orderId
