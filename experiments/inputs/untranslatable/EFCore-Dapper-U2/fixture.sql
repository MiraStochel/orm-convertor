CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NULL,
    [DisplayName]  NVARCHAR(100)   NOT NULL,
    [Email]        NVARCHAR(200)   NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Payments] (
    [PaymentId]      INT             NOT NULL,
    [CustomerId]     INT             NOT NULL,
    [Amount]         DECIMAL(18,2)   NOT NULL,
    [PaidAt]         DATETIME2(3)    NOT NULL,
    [Discriminator]  NVARCHAR(32)    NOT NULL,
    [CardLast4]      CHAR(4)         NULL,
    [Iban]           VARCHAR(34)     NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
    CONSTRAINT [FK_Payments_ShopCustomers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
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
INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [Name], [DisplayName], [Email]) VALUES
    (1, N'NOVAK TRADING S.R.O.', N'Novak',         N'orders@novak-trading.example.org'),
    (2, NULL,                    N'Bauer',         N'jan.bauer@example.com'),
    (3, N'KOVAC A SYNOVE',       N'Kovac & Sons',  N'office@kovac.example.org'),
    (4, N'Novak',                N'Petra Novak',   N'petra.novak@example.com');
GO
INSERT INTO [{{schema}}].[Payments] ([PaymentId], [CustomerId], [Amount], [PaidAt], [Discriminator], [CardLast4], [Iban]) VALUES
    (1, 1,  120.00, '2025-01-10T09:00:00.000', N'M31', '4242', NULL),
    (2, 1,  900.00, '2025-02-01T10:30:00.000', N'M42', NULL,   'CZ6508000000192000145399'),
    (3, 2,   35.50, '2025-02-03T16:45:00.000', N'M31', '1111', NULL),
    (4, 3,  560.00, '2025-02-20T08:15:00.000', N'M31', '0005', NULL),
    (5, 4,   75.00, '2025-03-02T12:00:00.000', N'M42', NULL,   'CZ4201000000195505030267'),
    (6, 2, 1500.00, '2025-03-15T14:20:00.000', N'M42', NULL,   'DE89370400440532013000'),
    (7, 4,  310.00, '2025-04-02T09:10:00.000', N'M31', NULL,   NULL),
    (8, 3,   95.00, '2025-04-11T15:30:00.000', N'M42', NULL,   NULL);
GO
INSERT INTO [{{schema}}].[ShopProducts] ([ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]) VALUES
    (1, N'Widget',  'SKU-W1',  120.0000, 0),
    (2, N'W_Bolt',  'SKU-W2',   15.5000, 0),
    (3, N'Whistle', 'SKU-W3',   12.5000, 0),
    (4, N'Anvil',   'SKU-A4',  250.0000, 1),
    (5, N'Bracket', 'SKU-B5',   80.0000, 0),
    (6, N'Zither',  'SKU-Z6', 1250.5000, 0),
    (7, N'Caliper', 'SKU-C7',  410.0000, 0),
    (8, N'Lathe',   'SKU-L8',  430.0000, 0);
GO
