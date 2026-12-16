SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM {{schema}}.ShopOrders AS o
                              WHERE o.CustomerId = @customerId AND o.IsCancelled = 1)
            THEN 1 ELSE 0 END AS bit) AS HasCancelled
