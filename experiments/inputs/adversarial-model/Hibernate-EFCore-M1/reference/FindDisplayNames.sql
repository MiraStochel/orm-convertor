SELECT c.CustomerId, COALESCE(c.Name + N' (' + c.Notes + N')', c.Name) FROM {{schema}}.ShopCustomers c
