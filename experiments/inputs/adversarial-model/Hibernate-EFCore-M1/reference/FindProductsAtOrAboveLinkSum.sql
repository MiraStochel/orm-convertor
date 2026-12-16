SELECT p.ProductId FROM {{schema}}.ShopProducts p WHERE p.ProductId >= (SELECT SUM(l.LinkId) FROM {{schema}}.ShopProductLinks l WHERE l.FromProductId = p.ProductId)
