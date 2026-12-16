SELECT p.PaymentId, p.OrderId, p.Amount
FROM {{schema}}.Payments AS p
WHERE p.PaymentType IN (N'C', N'T') AND p.Amount >= 500
