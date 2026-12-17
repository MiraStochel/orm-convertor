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
