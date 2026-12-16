SELECT c.CustomerId, c.Name FROM {{schema}}.ShopCustomers c WHERE c.Name + N' ' + c.Notes LIKE N'%e%'
