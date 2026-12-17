CREATE TABLE [{{schema}}].[ShopPriceHistory] (
    [ProductId]  INT            NOT NULL,
    [ValidFrom]  DATETIME2(0)   NULL,
    [Price]      DECIMAL(10,2)  NOT NULL,
    CONSTRAINT [UQ_ShopPriceHistory] UNIQUE ([ProductId], [ValidFrom])
);
GO

CREATE TABLE [{{schema}}].[ShopCoupons] (
    [Code]      VARCHAR(10)   NOT NULL,
    [Discount]  DECIMAL(5,2)  NOT NULL,
    CONSTRAINT [UQ_ShopCoupons_Code] UNIQUE ([Code])
);
GO
