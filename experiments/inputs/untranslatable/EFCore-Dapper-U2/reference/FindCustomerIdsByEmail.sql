SELECT c.CustomerId
FROM {{schema}}.ShopCustomers AS c
WHERE c.Email LIKE N'%' + @domain
