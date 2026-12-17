CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    [City]        NVARCHAR(50)   NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[Orders] (
    [OrderId]          INT            NOT NULL,
    [Total]            DECIMAL(10,2)  NOT NULL,
    [BuyerCustomerId]  INT            NULL,
    [PayerCustomerId]  INT            NOT NULL,
    [ShipTo_Street]    NVARCHAR(100)  NULL,
    [ShipTo_City]      NVARCHAR(50)   NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers_BuyerCustomerId] FOREIGN KEY ([BuyerCustomerId]) REFERENCES [{{schema}}].[Customers] ([CustomerId]),
    CONSTRAINT [FK_Orders_Customers_PayerCustomerId] FOREIGN KEY ([PayerCustomerId]) REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO
