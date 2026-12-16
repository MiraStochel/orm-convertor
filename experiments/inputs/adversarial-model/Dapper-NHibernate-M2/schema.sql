CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [City]         NVARCHAR(60)    NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Orders] (
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(0)    NOT NULL,
    [Status]       TINYINT         NOT NULL,
    [Total]        DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Payments] (
    [PaymentId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [ReceivedAt]   DATETIME        NOT NULL,
    [Amount]       DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
    CONSTRAINT [FK_Payments_Orders] FOREIGN KEY ([OrderId])
        REFERENCES [{{schema}}].[Orders] ([OrderId])
);
GO
