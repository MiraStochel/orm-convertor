SELECT p.PaymentId, p.OrderId, p.Amount
FROM {{schema}}.Payments AS p
WHERE p.PaymentType IN (N'31', N'42') AND p.Amount >= 720
