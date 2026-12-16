SELECT i.InvoiceId, DATEDIFF(WEEK, i.IssuedAt, i.PaidAt)
FROM {{schema}}.Invoices AS i
WHERE i.PaidAt IS NOT NULL
