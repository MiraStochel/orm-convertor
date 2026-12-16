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
INSERT INTO [{{schema}}].[Customers] ([CustomerId], [Name], [City]) VALUES
    (1, N'Alena Nováková', N'Praha'),
    (2, N'Bohumil Šťastný', N'Plzeň'),
    (3, N'Cyril Dvořák', N'Brno'),
    (4, N'Dana Malá', NULL);
GO
INSERT INTO [{{schema}}].[Products] ([ProductId], [Name], [UnitPrice]) VALUES
    (1, N'Anvil', 120.00), (2, N'Bracket', 4.50), (3, N'Chisel', 18.00), (4, N'Drill', 250.00);
GO
INSERT INTO [{{schema}}].[Orders] ([OrderId], [CustomerId], [PlacedAt], [Total]) VALUES
    (10, 1, '2025-03-03T09:00:00', 1250.00),
    (11, 1, '2025-03-05T14:30:00', 1500.00),
    (12, 2, '2025-03-31T10:20:30.1234567', 480.00),
    (13, 2, '2025-03-31T10:20:30.1250001', 1100.00),
    (14, 3, '2025-03-31T10:20:31', 90.00),
    (15, 3, '2025-04-02T08:15:00', 36.00);
GO
INSERT INTO [{{schema}}].[OrderLines] ([LineId], [OrderId], [ProductId], [Quantity]) VALUES
    (100, 10, 1, 5),
    (101, 10, 2, 10),
    (102, 11, 1, 6),
    (103, 11, 4, 3),
    (104, 12, 2, 8),
    (105, 13, 4, 4),
    (106, 13, 3, 7),
    (107, 14, 3, 5),
    (108, 15, 3, 8);
GO
