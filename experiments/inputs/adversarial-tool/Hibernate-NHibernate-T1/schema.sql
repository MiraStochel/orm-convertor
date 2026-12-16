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
