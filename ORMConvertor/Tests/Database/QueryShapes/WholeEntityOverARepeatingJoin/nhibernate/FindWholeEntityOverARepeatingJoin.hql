select c
from ShopCustomer c
inner join ShopOrder o with o.CustomerId = c.CustomerId
where o.OrderId < 3
