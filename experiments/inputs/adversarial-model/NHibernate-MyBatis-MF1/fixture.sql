CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProfiles] (
    [ProfileId]  INT           NOT NULL,
    [Nickname]   NVARCHAR(50)  NULL,
    CONSTRAINT [PK_ShopProfiles] PRIMARY KEY ([ProfileId]),
    CONSTRAINT [FK_ShopProfiles_ShopCustomers] FOREIGN KEY ([ProfileId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopCards] (
    [CardId]      INT           NOT NULL,
    [CardNumber]  NVARCHAR(20)  NOT NULL,
    [OwnerId]     INT           NOT NULL,
    CONSTRAINT [PK_ShopCards] PRIMARY KEY ([CardId]),
    CONSTRAINT [UQ_ShopCards_OwnerId] UNIQUE ([OwnerId]),
    CONSTRAINT [FK_ShopCards_ShopCustomers] FOREIGN KEY ([OwnerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrders] (
    [OrderId]      INT            NOT NULL,
    [CustomerId]   INT            NOT NULL,
    [Amount]       DECIMAL(10,2)  NOT NULL,
    [IsCancelled]  BIT            NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [Name]) VALUES
    (1, N'Alice'),
    (2, N'Bob'),
    (3, N'Cyril');
GO

INSERT INTO [{{schema}}].[ShopProfiles] ([ProfileId], [Nickname]) VALUES
    (1, N'ali'),
    (3, N'cyr');
GO

INSERT INTO [{{schema}}].[ShopCards] ([CardId], [CardNumber], [OwnerId]) VALUES
    (1, N'1111', 3),
    (2, N'2222', 1);
GO

INSERT INTO [{{schema}}].[ShopOrders] ([OrderId], [CustomerId], [Amount], [IsCancelled]) VALUES
    (10, 1, 100.00, 0),
    (11, 1, 50.00, 1),
    (12, 2, 70.00, 0),
    (13, 3, 20.00, 1);
GO
