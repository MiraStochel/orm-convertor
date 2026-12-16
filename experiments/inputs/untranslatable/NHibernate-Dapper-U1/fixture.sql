CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [Email]        VARCHAR(200)    NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]       INT             NOT NULL,
    [ProductName]     NVARCHAR(100)   NOT NULL,
    [Sku]             VARCHAR(32)     NOT NULL,
    [UnitPrice]       DECIMAL(18,4)   NOT NULL,
    [IsDiscontinued]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
);
GO
CREATE TABLE [{{schema}}].[ShopOrders] (
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(3)    NOT NULL,
    [IsCancelled]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([CompanyId], [OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[ShopOrderLines] (
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [LineNumber]   INT             NOT NULL,
    [ProductId]    INT             NOT NULL,
    [Quantity]     INT             NOT NULL,
    [UnitPrice]    DECIMAL(18,4)   NOT NULL,
    CONSTRAINT [PK_ShopOrderLines] PRIMARY KEY ([CompanyId], [OrderId], [LineNumber]),
    CONSTRAINT [FK_ShopOrderLines_ShopOrders] FOREIGN KEY ([CompanyId], [OrderId])
        REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId]),
    CONSTRAINT [FK_ShopOrderLines_ShopProducts] FOREIGN KEY ([ProductId])
        REFERENCES [{{schema}}].[ShopProducts] ([ProductId])
);
GO

INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [Name], [Email])
VALUES
    (1, N'Alice', 'YWxpY2VAZXhhbXBsZS5jb20='),
    (2, N'Bob',   'Ym9iQGV4YW1wbGUuY29t'),
    (3, N'Carol', 'Y2Fyb2xAZXhhbXBsZS5vcmc=');
GO

INSERT INTO [{{schema}}].[ShopProducts] ([ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued])
VALUES
    (1, N'Anvil',   'AN-1', 120.0000, 0),
    (2, N'Bracket', 'BR-2',   8.5000, 1),
    (3, N'Clamp',   'CL-3',   6.0000, 1),
    (4, N'Drill',   'DR-4', 150.0000, 0),
    (5, N'Easel',   'EA-5',   9.0000, 1);
GO

INSERT INTO [{{schema}}].[ShopOrders] ([CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled])
VALUES
    (1, 1, 1, '2025-01-10T09:00:00.000', 0),
    (1, 2, 2, '2025-03-05T14:30:00.000', 0),
    (1, 3, 1, '2025-04-20T08:15:00.000', 1),
    (2, 1, 3, '2025-02-01T10:00:00.000', 0),
    (2, 2, 1, '2025-05-15T11:20:00.000', 0);
GO

INSERT INTO [{{schema}}].[ShopOrderLines] ([CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice])
VALUES
    (1, 1, 1, 1, 1, 120.0000),
    (1, 1, 2, 2, 4,   8.5000),
    (1, 2, 1, 4, 1, 150.0000),
    (2, 1, 1, 2, 2,   8.5000),
    (2, 2, 1, 1, 1, 120.0000);
GO
