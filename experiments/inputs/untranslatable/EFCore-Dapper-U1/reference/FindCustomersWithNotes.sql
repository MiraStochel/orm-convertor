SELECT c.CustomerId, c.Name, c.Notes
FROM {{schema}}.ShopCustomers AS c
WHERE c.Notes IS NOT NULL
