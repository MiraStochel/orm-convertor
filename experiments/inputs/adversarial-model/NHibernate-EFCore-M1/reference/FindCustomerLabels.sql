SELECT c.CustomerId, (c.Name + N' (' + c.Notes + N')') FROM {{schema}}.ShopCustomers c
