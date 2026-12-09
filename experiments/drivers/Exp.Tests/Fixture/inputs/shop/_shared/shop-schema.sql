CREATE TABLE {{schema}}.Product (
    ProductId int NOT NULL PRIMARY KEY,
    ProductName nvarchar(100) NOT NULL,
    Price decimal(18, 2) NOT NULL
);
GO
