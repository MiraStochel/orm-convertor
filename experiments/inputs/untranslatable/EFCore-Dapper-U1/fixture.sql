CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]   INT             IDENTITY(1,1) NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [Notes]        NVARCHAR(400)   NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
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
CREATE TABLE [{{schema}}].[ShopShipments] (
    [ShipmentId]   INT             NOT NULL,
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [Status]       TINYINT         NOT NULL,
    [ShippedAt]    DATETIME2(3)    NULL,
    CONSTRAINT [PK_ShopShipments] PRIMARY KEY ([ShipmentId]),
    CONSTRAINT [FK_ShopShipments_ShopOrders] FOREIGN KEY ([CompanyId], [OrderId])
        REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId])
);
GO

SET IDENTITY_INSERT [{{schema}}].[ShopCustomers] ON;
INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [Name], [Notes])
VALUES
    (1, N'Alice', NULL),
    (2, N'Bob',   N'Prefers email'),
    (3, N'Carol', NULL),
    (4, N'Adam',  N'Gate code 4410');
SET IDENTITY_INSERT [{{schema}}].[ShopCustomers] OFF;
GO

INSERT INTO [{{schema}}].[ShopOrders] ([CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled])
VALUES
    (1, 1, 1, '2025-01-10T09:00:00.000', 0),
    (1, 2, 2, '2025-03-05T14:30:00.000', 0),
    (1, 3, 1, '2025-04-20T08:15:00.000', 1),
    (1, 4, 3, '2025-06-01T16:45:00.000', 0),
    (2, 1, 1, '2025-02-01T10:00:00.000', 0),
    (2, 2, 4, '2025-05-15T11:20:00.000', 0),
    (2, 3, 2, '2024-12-01T12:00:00.000', 1),
    (2, 4, 3, '2025-07-02T10:40:00.000', 1);
GO

INSERT INTO [{{schema}}].[ShopShipments] ([ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt])
VALUES
    (1, 1, 1, 26, '2025-01-12T08:00:00.000'),
    (2, 1, 2, 19, '2025-03-07T07:30:00.000'),
    (3, 1, 4, 12, NULL),
    (4, 2, 1, 26, '2025-02-03T09:00:00.000'),
    (5, 2, 2, 7, NULL),
    (6, 1, 1, 33, '2025-01-20T13:00:00.000'),
    (7, 2, 2, 19, '2025-05-17T10:00:00.000'),
    (8, 1, 2, 19, NULL),
    (9, 1, 3, 12, '2025-04-22T09:00:00.000');
GO
