SELECT c.CustomerId, c.ShipStreet AS Street
FROM {{schema}}.ShopCustomers AS c
WHERE c.ShipCity = @city
