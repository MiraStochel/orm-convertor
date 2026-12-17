CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    [City]        NVARCHAR(50)   NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[Orders] (
    [OrderId]          INT            NOT NULL,
    [Total]            DECIMAL(10,2)  NOT NULL,
    [BuyerCustomerId]  INT            NULL,
    [PayerCustomerId]  INT            NOT NULL,
    [ShipTo_Street]    NVARCHAR(100)  NULL,
    [ShipTo_City]      NVARCHAR(50)   NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers_BuyerCustomerId] FOREIGN KEY ([BuyerCustomerId]) REFERENCES [{{schema}}].[Customers] ([CustomerId]),
    CONSTRAINT [FK_Orders_Customers_PayerCustomerId] FOREIGN KEY ([PayerCustomerId]) REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO

INSERT INTO [{{schema}}].[Customers] ([CustomerId], [Name], [City]) VALUES
    (1, N'Alice', N'Brno'),
    (2, N'Bob', NULL),
    (3, N'Cyril', N'Praha'),
    (4, N'Dana', NULL);
GO

INSERT INTO [{{schema}}].[Orders] ([OrderId], [Total], [BuyerCustomerId], [PayerCustomerId], [ShipTo_Street], [ShipTo_City]) VALUES
    (10, 120.00, 1, 1, N'Husova 1', N'Brno'),
    (11, 80.00, NULL, 2, N'Dlouhá 5', N'Praha'),
    (12, 45.50, 3, 1, N'Masarykova 3', N'Brno'),
    (13, 300.00, 2, 3, N'Národní 1', N'Praha'),
    (14, 15.00, NULL, 4, N'Údolní 7', N'Brno');
GO
