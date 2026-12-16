SELECT i.InvoiceId, c.Name
FROM {{schema}}.ShopInvoices AS i
JOIN {{schema}}.ShopCustomers AS c ON c.CustomerNumber = i.CustomerNumber
