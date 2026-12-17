SELECT c.Name, p.Nickname
FROM {{schema}}.ShopCustomers AS c
JOIN {{schema}}.ShopProfiles AS p ON p.CustomerId = c.CustomerId
