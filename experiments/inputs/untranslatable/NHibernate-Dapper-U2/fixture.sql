CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[ShopOrders] (
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(3)    NOT NULL,
    [IsCancelled]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Payments] (
    [PaymentId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [Amount]       DECIMAL(18,2)   NOT NULL,
    [PaymentType]  NVARCHAR(16)    NOT NULL,
    [CardLast4]    CHAR(4)         NULL,
    [Iban]         VARCHAR(34)     NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
    CONSTRAINT [FK_Payments_ShopOrders] FOREIGN KEY ([OrderId])
        REFERENCES [{{schema}}].[ShopOrders] ([OrderId])
);
GO
INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [Name]) VALUES
    (1, N'Alice'), (2, N'Bob'), (3, N'Carol');
GO
INSERT INTO [{{schema}}].[ShopOrders] ([OrderId], [CustomerId], [PlacedAt], [IsCancelled]) VALUES
    (1, 1, '2024-12-31T10:00:00.000', 0),
    (2, 2, '2025-01-03T09:00:00.000', 0),
    (3, 1, '2025-01-05T18:30:00.000', 0),
    (4, 3, '2023-01-01T11:00:00.000', 0),
    (5, 2, '2025-03-12T14:00:00.000', 1),
    (6, 3, '2025-06-30T08:00:00.000', 0),
    (7, 2, '2025-04-03T10:15:00.000', 0),
    (8, 3, '2024-04-05T16:20:00.000', 1),
    (9, 3, '2025-04-09T09:45:00.000', 0);
GO
INSERT INTO [{{schema}}].[Payments] ([PaymentId], [OrderId], [Amount], [PaymentType], [CardLast4], [Iban]) VALUES
    (1, 1,  250.00, N'31', '4242', NULL),
    (2, 2, 1200.00, N'42', NULL,   'CZ6508000000192000145399'),
    (3, 3,   45.00, N'31', '1111', NULL),
    (4, 4,  600.00, N'31', '0005', NULL),
    (5, 6,   80.00, N'42', NULL,   'DE89370400440532013000'),
    (6, 5,  730.00, N'31', NULL,   NULL),
    (7, 6,  710.00, N'42', NULL,   NULL);
GO
