SELECT c.Name, k.CardNumber
FROM {{schema}}.ShopCustomers AS c
JOIN {{schema}}.ShopCards AS k ON k.OwnerId = c.CustomerId
