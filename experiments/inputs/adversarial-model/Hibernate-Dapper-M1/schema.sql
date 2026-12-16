CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [City]         NVARCHAR(60)    NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Products] (
    [ProductId]    INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [UnitPrice]    DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId])
);
GO
CREATE TABLE [{{schema}}].[Orders] (
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(7)    NOT NULL,
    [Total]        DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[OrderLines] (
    [LineId]       INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [ProductId]    INT             NOT NULL,
    [Quantity]     INT             NOT NULL,
    CONSTRAINT [PK_OrderLines] PRIMARY KEY ([LineId]),
    CONSTRAINT [FK_OrderLines_Orders] FOREIGN KEY ([OrderId])
        REFERENCES [{{schema}}].[Orders] ([OrderId]),
    CONSTRAINT [FK_OrderLines_Products] FOREIGN KEY ([ProductId])
        REFERENCES [{{schema}}].[Products] ([ProductId])
);
GO
