select c.Name, sum(o.Amount)
from ShopCustomer c
    join c.OpenOrders o
group by c.Name
