SELECT ProductId, ProductName, Price FROM {{schema}}.Product WHERE Price <= @maxPrice
