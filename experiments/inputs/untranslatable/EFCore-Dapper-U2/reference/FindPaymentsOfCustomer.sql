SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
FROM {{schema}}.Payments AS p
WHERE p.CustomerId = @customerId
ORDER BY p.PaidAt
