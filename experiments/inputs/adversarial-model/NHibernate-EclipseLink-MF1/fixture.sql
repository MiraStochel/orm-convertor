CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProfiles] (
    [CustomerId]  INT           NOT NULL,
    [Nickname]    NVARCHAR(50)  NULL,
    CONSTRAINT [PK_ShopProfiles] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK_ShopProfiles_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]  INT            NOT NULL,
    [Name]       NVARCHAR(100)  NOT NULL,
    [Version]    ROWVERSION     NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[User] (
    [UserId]  INT           NOT NULL,
    [Key]     NVARCHAR(20)  NOT NULL,
    [Login]   NVARCHAR(50)  NOT NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([UserId])
);
GO

CREATE TABLE [{{schema}}].[ShopItems] (
    [ItemId]  INT      NOT NULL,
    [Code]    CHAR(6)  NOT NULL,
    CONSTRAINT [PK_ShopItems] PRIMARY KEY ([ItemId])
);
GO

INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [Name]) VALUES
    (1, N'Alice'),
    (2, N'Bob'),
    (3, N'Cyril');
GO

INSERT INTO [{{schema}}].[ShopProfiles] ([CustomerId], [Nickname]) VALUES
    (1, N'ali'),
    (3, N'cyr');
GO

INSERT INTO [{{schema}}].[ShopProducts] ([ProductId], [Name]) VALUES
    (1, N'Anvil'),
    (2, N'Bolt');
GO

INSERT INTO [{{schema}}].[User] ([UserId], [Key], [Login]) VALUES
    (1, N'k-100', N'ann'),
    (2, N'k-200', N'bob');
GO

INSERT INTO [{{schema}}].[ShopItems] ([ItemId], [Code]) VALUES
    (1, 'AB'),
    (2, 'XYZ123'),
    (3, 'Q 7');
GO
