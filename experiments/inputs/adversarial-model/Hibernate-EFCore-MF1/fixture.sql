CREATE TABLE [{{schema}}].[Client] (
    [ClientId]  INT            NOT NULL,
    [Name]      NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_Client] PRIMARY KEY ([ClientId])
);
GO

CREATE TABLE [{{schema}}].[ShopCarriers] (
    [CarrierId]  INT           NOT NULL,
    [Name]       NVARCHAR(50)  NOT NULL,
    CONSTRAINT [PK_ShopCarriers] PRIMARY KEY ([CarrierId])
);
GO

CREATE TABLE [{{schema}}].[ShopPurchases] (
    [CompanyId]   INT            NOT NULL,
    [PurchaseId]  INT            NOT NULL,
    [State]       VARCHAR(16)    NOT NULL,
    [Total]       DECIMAL(10,2)  NOT NULL,
    CONSTRAINT [PK_ShopPurchases] PRIMARY KEY ([CompanyId], [PurchaseId])
);
GO

CREATE TABLE [{{schema}}].[ShopShipments] (
    [ShipmentId]         INT  NOT NULL,
    [Carrier_CarrierId]  INT  NOT NULL,
    [PurchaseRef]        INT  NOT NULL,
    [CompanyRef]         INT  NOT NULL,
    CONSTRAINT [PK_ShopShipments] PRIMARY KEY ([ShipmentId]),
    CONSTRAINT [FK_ShopShipments_ShopCarriers] FOREIGN KEY ([Carrier_CarrierId]) REFERENCES [{{schema}}].[ShopCarriers] ([CarrierId]),
    CONSTRAINT [FK_ShopShipments_ShopPurchases] FOREIGN KEY ([CompanyRef], [PurchaseRef]) REFERENCES [{{schema}}].[ShopPurchases] ([CompanyId], [PurchaseId])
);
GO

INSERT INTO [{{schema}}].[Client] ([ClientId], [Name]) VALUES
    (1, N'Acme'),
    (2, N'Beta');
GO

INSERT INTO [{{schema}}].[ShopCarriers] ([CarrierId], [Name]) VALUES
    (1, N'PPL'),
    (2, N'DPD'),
    (3, N'GLS');
GO

INSERT INTO [{{schema}}].[ShopPurchases] ([CompanyId], [PurchaseId], [State], [Total]) VALUES
    (1, 1, 'OPEN', 10.00),
    (1, 2, 'SHIPPED', 20.00),
    (2, 1, 'SHIPPED', 30.00),
    (3, 1, 'CLOSED', 40.00),
    (2, 3, 'OPEN', 50.00);
GO

INSERT INTO [{{schema}}].[ShopShipments] ([ShipmentId], [Carrier_CarrierId], [PurchaseRef], [CompanyRef]) VALUES
    (100, 2, 2, 1),
    (101, 1, 1, 2),
    (102, 3, 1, 3),
    (103, 2, 3, 2);
GO
