CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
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
CREATE TABLE [{{schema}}].[Invoices] (
    [InvoiceId]    INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [IssuedAt]     DATETIME2(0)    NOT NULL,
    [PaidAt]       DATETIME2(0)    NULL,
    [Total]        DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Invoices] PRIMARY KEY ([InvoiceId]),
    CONSTRAINT [FK_Invoices_Customers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[InvoiceLines] (
    [LineId]       INT             NOT NULL,
    [InvoiceId]    INT             NOT NULL,
    [ProductId]    INT             NOT NULL,
    [Quantity]     INT             NOT NULL,
    CONSTRAINT [PK_InvoiceLines] PRIMARY KEY ([LineId]),
    CONSTRAINT [FK_InvoiceLines_Invoices] FOREIGN KEY ([InvoiceId])
        REFERENCES [{{schema}}].[Invoices] ([InvoiceId]),
    CONSTRAINT [FK_InvoiceLines_Products] FOREIGN KEY ([ProductId])
        REFERENCES [{{schema}}].[Products] ([ProductId])
);
GO
INSERT INTO [{{schema}}].[Customers] ([CustomerId], [Name]) VALUES
    (1, N'Alena Nováková'), (2, N'Bohumil Šťastný'), (3, N'Cyril Dvořák'), (4, N'Dana Malá');
GO
INSERT INTO [{{schema}}].[Products] ([ProductId], [Name], [UnitPrice]) VALUES
    (1, N'Anvil', 120.00), (2, N'Bracket', 4.50), (3, N'Chisel', 18.00), (4, N'Drill', 250.00);
GO
INSERT INTO [{{schema}}].[Invoices] ([InvoiceId], [CustomerId], [IssuedAt], [PaidAt], [Total]) VALUES
    (10, 1, '2025-03-03T09:00:00', '2025-03-16T18:00:00', 1250.00),
    (11, 1, '2025-03-05T14:30:00', '2025-03-07T10:00:00', 1500.00),
    (12, 2, '2025-03-29T23:00:00', '2025-03-30T01:00:00', 480.00),
    (13, 2, '2025-03-31T10:20:30', NULL, 1250.00),
    (14, 3, '2025-03-31T10:20:31', '2025-04-14T09:00:00', 90.00),
    (15, 3, '2025-04-02T08:15:00', '2025-04-05T08:15:00', 36.00);
GO
INSERT INTO [{{schema}}].[InvoiceLines] ([LineId], [InvoiceId], [ProductId], [Quantity]) VALUES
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
