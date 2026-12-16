SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
FROM {{schema}}.Payments AS p
WHERE p.Discriminator = N'card' AND p.Amount >= @minAmount
