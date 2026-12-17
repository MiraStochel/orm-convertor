CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopCards] (
    [CardId]      INT           NOT NULL,
    [CardNumber]  NVARCHAR(20)  NOT NULL,
    [CustomerId]  INT           NOT NULL,
    CONSTRAINT [PK_ShopCards] PRIMARY KEY ([CardId]),
    CONSTRAINT [UQ_ShopCards_CustomerId] UNIQUE ([CustomerId]),
    CONSTRAINT [FK_ShopCards_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProfiles] (
    [CustomerId]  INT           NOT NULL,
    [Nickname]    NVARCHAR(50)  NULL,
    CONSTRAINT [PK_ShopProfiles] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK_ShopProfiles_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrders] (
    [CompanyId]  INT           NOT NULL,
    [OrderId]    INT           NOT NULL,
    [PlacedBy]   NVARCHAR(50)  NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([CompanyId], [OrderId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrderNotes] (
    [OrderId]    INT            NOT NULL,
    [CompanyId]  INT            NOT NULL,
    [Text]       NVARCHAR(200)  NOT NULL,
    CONSTRAINT [PK_ShopOrderNotes] PRIMARY KEY ([OrderId], [CompanyId]),
    CONSTRAINT [FK_ShopOrderNotes_ShopOrders] FOREIGN KEY ([CompanyId], [OrderId]) REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId])
);
GO

CREATE TABLE [{{schema}}].[ShopShipments] (
    [ShipmentId]  INT           NOT NULL,
    [Carrier]     NVARCHAR(50)  NOT NULL,
    [OrderRef]    INT           NOT NULL,
    [CompanyRef]  INT           NOT NULL,
    CONSTRAINT [PK_ShopShipments] PRIMARY KEY ([ShipmentId]),
    CONSTRAINT [FK_ShopShipments_ShopOrders] FOREIGN KEY ([CompanyRef], [OrderRef]) REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId])
);
GO

INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [Name]) VALUES
    (1, N'Alice'),
    (2, N'Bob'),
    (3, N'Cyril'),
    (4, N'Dana');
GO

INSERT INTO [{{schema}}].[ShopCards] ([CardId], [CardNumber], [CustomerId]) VALUES
    (1, N'1111', 3),
    (2, N'2222', 1),
    (3, N'3333', 4);
GO

INSERT INTO [{{schema}}].[ShopProfiles] ([CustomerId], [Nickname]) VALUES
    (1, N'ali'),
    (3, N'cyr');
GO

INSERT INTO [{{schema}}].[ShopOrders] ([CompanyId], [OrderId], [PlacedBy]) VALUES
    (1, 1, N'ann'),
    (1, 2, N'bob'),
    (2, 1, N'cyril'),
    (3, 1, N'dana'),
    (2, 3, N'eva');
GO

INSERT INTO [{{schema}}].[ShopOrderNotes] ([OrderId], [CompanyId], [Text]) VALUES
    (2, 1, N'note of 1/2'),
    (1, 2, N'note of 2/1'),
    (1, 3, N'note of 3/1');
GO

INSERT INTO [{{schema}}].[ShopShipments] ([ShipmentId], [Carrier], [OrderRef], [CompanyRef]) VALUES
    (100, N'PPL', 2, 1),
    (101, N'DPD', 1, 2),
    (102, N'GLS', 1, 3),
    (103, N'PPL', 3, 2);
GO
