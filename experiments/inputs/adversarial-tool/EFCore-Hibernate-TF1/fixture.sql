CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[Profiles] (
    [CustomerId]  INT           NOT NULL,
    [Nickname]    NVARCHAR(50)  NOT NULL,
    CONSTRAINT [PK_Profiles] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK_Profiles_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[Orders] (
    [OrderId]          INT            NOT NULL,
    [BuyerCustomerId]  INT            NULL,
    [State]            INT            NOT NULL,
    [Total]            DECIMAL(10,2)  NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers_BuyerCustomerId] FOREIGN KEY ([BuyerCustomerId]) REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO

INSERT INTO [{{schema}}].[Customers] ([CustomerId], [Name]) VALUES
    (1, N'Alice'),
    (2, N'Bob'),
    (3, N'Cyril');
GO

INSERT INTO [{{schema}}].[Profiles] ([CustomerId], [Nickname]) VALUES
    (1, N'ali'),
    (3, N'cyr');
GO

INSERT INTO [{{schema}}].[Orders] ([OrderId], [BuyerCustomerId], [State], [Total]) VALUES
    (10, 1, 1, 100.00),
    (11, NULL, 2, 50.00),
    (12, 2, 2, 70.00),
    (13, 3, 3, 20.00);
GO
