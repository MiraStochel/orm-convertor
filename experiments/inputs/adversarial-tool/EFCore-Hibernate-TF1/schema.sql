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
