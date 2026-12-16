SELECT c.CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE CONCAT(c.Name, ' (', CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END, ')') END
FROM {{schema}}.ShopCustomers AS c
