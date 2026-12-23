SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
FROM {{schema}}.Payments AS p
WHERE p.PaymentType = N'31' AND p.Amount >= @minAmount
