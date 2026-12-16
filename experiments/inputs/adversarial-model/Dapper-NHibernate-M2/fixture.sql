CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [City]         NVARCHAR(60)    NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Orders] (
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(0)    NOT NULL,
    [Status]       TINYINT         NOT NULL,
    [Total]        DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Payments] (
    [PaymentId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [ReceivedAt]   DATETIME        NOT NULL,
    [Amount]       DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
    CONSTRAINT [FK_Payments_Orders] FOREIGN KEY ([OrderId])
        REFERENCES [{{schema}}].[Orders] ([OrderId])
);
GO
INSERT INTO [{{schema}}].[Customers] ([CustomerId], [Name], [City]) VALUES
    (1, N'Alena Nováková', N'Praha'),
    (2, N'Bohumil Šťastný', N'Plzeň'),
    (3, N'Cyril Dvořák', N'Brno'),
    (4, N'Dana Malá', NULL),
    (5, N'Emil Černý', N'Plzeň'),
    (6, N'František Kos', N'Plzen');
GO
INSERT INTO [{{schema}}].[Orders] ([OrderId], [CustomerId], [PlacedAt], [Status], [Total]) VALUES
    (10, 1, '2025-03-03T09:00:00', 1, 250.00),
    (11, 2, '2025-03-05T14:30:00', 2, 1200.00),
    (12, 3, '2025-03-08T08:15:00', 3, 480.00),
    (13, 5, '2025-03-12T19:45:00', 2, 1200.00),
    (14, 1, '2025-03-20T11:00:00', 1, 990.00),
    (15, 6, '2025-03-22T16:20:00', 2, 320.00),
    (16, 3, '2025-03-25T10:05:00', 2, 1500.00),
    (17, 2, '2025-03-28T13:40:00', 1, 780.00);
GO
INSERT INTO [{{schema}}].[Payments] ([PaymentId], [OrderId], [ReceivedAt], [Amount]) VALUES
    (100, 10, '2025-03-31T10:20:30.123', 250.00),
    (101, 11, '2025-03-31T10:20:30.127', 1200.00),
    (102, 13, '2025-03-31T10:20:31.000', 600.00),
    (103, 14, '2025-04-02T08:15:00.997', 990.00),
    (104, 13, '2025-04-02T08:15:01.000', 600.00),
    (105, 16, '2025-04-03T17:00:00.000', 1500.00);
GO
