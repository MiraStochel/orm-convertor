SELECT o.OrderId, o.ShipTo_Street AS Street
FROM {{schema}}.Orders AS o
WHERE o.ShipTo_City = @city
