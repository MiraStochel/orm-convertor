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

INSERT INTO [{{schema}}].[ShopPriceHistory] ([ProductId], [ValidFrom], [Price]) VALUES
    (1, NULL, 10.00),
    (1, '2026-01-01T00:00:00', 12.00),
    (1, '2026-06-01T00:00:00', 13.50),
    (2, NULL, 5.00),
    (2, '2026-03-01T00:00:00', 6.00);
GO

INSERT INTO [{{schema}}].[ShopCoupons] ([Code], [Discount]) VALUES
    ('SPRING', 10.00),
    ('VIP', 25.00);
GO
