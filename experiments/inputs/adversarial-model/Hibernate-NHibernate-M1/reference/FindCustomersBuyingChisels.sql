SELECT DISTINCT c.CustomerId, c.Name
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Invoices AS i ON i.CustomerId = c.CustomerId
INNER JOIN {{schema}}.InvoiceLines AS l ON l.InvoiceId = i.InvoiceId
INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
WHERE p.Name = N'Chisel'
