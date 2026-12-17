SELECT c.CustomerId, p.Nickname
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Profiles AS p ON p.CustomerId = c.CustomerId
