select c.Name as Name, coalesce(o.PlacedAt, '2024-12-24 18:30') as LastOrderAt
from ShopCustomer c
left join ShopOrder o with o.CustomerId = c.CustomerId and o.PlacedAt > '2025-01-01'
