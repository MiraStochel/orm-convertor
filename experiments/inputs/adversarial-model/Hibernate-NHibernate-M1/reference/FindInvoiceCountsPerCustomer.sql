SELECT c.CustomerId, COUNT(i.InvoiceId)
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Invoices AS i ON i.CustomerId = c.CustomerId
GROUP BY c.CustomerId
