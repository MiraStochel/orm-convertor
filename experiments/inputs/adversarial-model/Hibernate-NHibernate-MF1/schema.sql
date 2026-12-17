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
