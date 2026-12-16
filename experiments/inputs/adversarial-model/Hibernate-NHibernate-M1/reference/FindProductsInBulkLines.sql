SELECT DISTINCT p.ProductId, p.Name, p.UnitPrice
FROM {{schema}}.InvoiceLines AS l
INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
WHERE l.Quantity >= 5
