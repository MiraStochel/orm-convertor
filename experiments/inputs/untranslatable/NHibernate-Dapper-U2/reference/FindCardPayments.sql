SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
FROM {{schema}}.Payments AS p
WHERE p.PaymentType = N'C' AND p.Amount >= @minAmount
