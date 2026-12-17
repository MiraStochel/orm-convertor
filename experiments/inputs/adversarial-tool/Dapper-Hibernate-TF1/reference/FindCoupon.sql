SELECT c.Code, c.Discount
FROM {{schema}}.ShopCoupons AS c
WHERE c.Code = @code
