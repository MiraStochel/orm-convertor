SELECT c.CustomerId, c.DisplayName AS Name, c.Email
FROM {{schema}}.ShopCustomers AS c
WHERE c.DisplayName = @name
