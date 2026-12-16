CREATE TABLE [{{schema}}].[ShopParties] (
    [PartyId]      INT            NOT NULL,
    [PartyType]    CHAR(1)        NOT NULL,
    [Name]         NVARCHAR(100)  NOT NULL,
    [CreditLimit]  DECIMAL(18,2)  NULL,
    [SupplierSku]  VARCHAR(32)    NULL,
    CONSTRAINT [PK_ShopParties] PRIMARY KEY ([PartyId])
);
GO

CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]      INT            NOT NULL,
    [CustomerNumber]  INT            NOT NULL,
    [Name]            NVARCHAR(100)  NOT NULL,
    [ShipStreet]      NVARCHAR(100)  NULL,
    [ShipCity]        NVARCHAR(50)   NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [UQ_ShopCustomers_CustomerNumber] UNIQUE ([CustomerNumber])
);
GO

CREATE TABLE [{{schema}}].[ShopOrders] (
    [OrderId]      INT            NOT NULL,
    [CustomerId]   INT            NOT NULL,
    [Amount]       DECIMAL(18,2)  NOT NULL,
    [IsCancelled]  BIT            NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopInvoices] (
    [InvoiceId]       INT            NOT NULL,
    [CustomerNumber]  INT            NOT NULL,
    [Amount]          DECIMAL(18,2)  NOT NULL,
    CONSTRAINT [PK_ShopInvoices] PRIMARY KEY ([InvoiceId]),
    CONSTRAINT [FK_ShopInvoices_ShopCustomers] FOREIGN KEY ([CustomerNumber]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerNumber])
);
GO

CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]       INT            NOT NULL,
    [ProductName]     NVARCHAR(100)  NOT NULL,
    [UnitPrice]       DECIMAL(18,2)  NOT NULL,
    [IsDiscontinued]  BIT            NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[ShopProductTags] (
    [ProductId]  INT          NOT NULL,
    [Tag]        VARCHAR(32)  NOT NULL,
    CONSTRAINT [PK_ShopProductTags] PRIMARY KEY ([ProductId], [Tag]),
    CONSTRAINT [FK_ShopProductTags_ShopProducts] FOREIGN KEY ([ProductId]) REFERENCES [{{schema}}].[ShopProducts] ([ProductId])
);
GO

INSERT INTO [{{schema}}].[ShopParties] ([PartyId], [PartyType], [Name], [CreditLimit], [SupplierSku]) VALUES
    (1, 'B', N'Alfa', 1000.00, NULL),
    (2, 'V', N'Beta', NULL, 'SKU-2'),
    (3, 'B', N'Gama', NULL, NULL),
    (4, 'V', N'Delta', NULL, 'SKU-4');
GO

INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [CustomerNumber], [Name], [ShipStreet], [ShipCity]) VALUES
    (1, 3, N'Alice', N'Husova 1', N'Brno'),
    (2, 1, N'Bob', N'Dlouhá 5', N'Praha'),
    (3, 2, N'Cyril', NULL, N'Brno'),
    (4, 4, N'Dana', NULL, NULL);
GO

INSERT INTO [{{schema}}].[ShopOrders] ([OrderId], [CustomerId], [Amount], [IsCancelled]) VALUES
    (10, 1, 120.00, 0),
    (11, 1, 80.00, 0),
    (12, 1, 45.50, 1),
    (13, 2, 300.00, 0),
    (14, 3, 15.00, 1);
GO

INSERT INTO [{{schema}}].[ShopInvoices] ([InvoiceId], [CustomerNumber], [Amount]) VALUES
    (100, 1, 120.00),
    (101, 2, 80.00),
    (102, 3, 45.50),
    (103, 4, 15.00),
    (104, 1, 300.00);
GO

INSERT INTO [{{schema}}].[ShopProducts] ([ProductId], [ProductName], [UnitPrice], [IsDiscontinued]) VALUES
    (1, N'Wrench', 25.00, 0),
    (2, N'Hammer', 140.00, 0),
    (3, N'Clamp', 9.50, 0),
    (4, N'Drill', 310.00, 1),
    (5, N'Saw', 180.00, 0);
GO

INSERT INTO [{{schema}}].[ShopProductTags] ([ProductId], [Tag]) VALUES
    (1, 'eco'), (1, 'tool'), (2, 'tool'), (3, 'tool'), (4, 'tool'), (5, 'eco'), (5, 'garden');
GO
