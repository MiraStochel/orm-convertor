CREATE TABLE {{schema}}.Product (
    ProductId int NOT NULL PRIMARY KEY,
    ProductName nvarchar(100) NOT NULL,
    Price decimal(18, 2) NOT NULL
);
GO
INSERT INTO {{schema}}.Product (ProductId, ProductName, Price) VALUES (1, N'Pen', 20), (2, N'Desk', 900);
GO
