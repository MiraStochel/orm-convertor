SELECT TOP (2) WITH TIES i.InvoiceId, i.Total
FROM {{schema}}.Invoices AS i
ORDER BY i.Total DESC
