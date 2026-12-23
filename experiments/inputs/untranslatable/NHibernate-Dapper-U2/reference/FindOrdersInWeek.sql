-- week() (outside the input): the week of the fiscal year, which starts on 1 April; its first seven days are week 1
SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders AS o
WHERE DATEDIFF(day, DATEFROMPARTS(YEAR(DATEADD(month, -3, o.PlacedAt)), 4, 1), o.PlacedAt) / 7 + 1 = @week
