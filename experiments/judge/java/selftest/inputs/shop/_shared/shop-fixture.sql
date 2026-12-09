-- The Shop domain of the self-test of the judge: seven tables and their rows.
-- The schema is written as {{schema}}; batches are separated by GO.

CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]   INT             IDENTITY(1,1) NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [Notes]        NVARCHAR(400)   NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]       INT             NOT NULL,
    [ProductName]     NVARCHAR(100)   NOT NULL,
    [Sku]             VARCHAR(32)     NOT NULL,
    [UnitPrice]       DECIMAL(18,4)   NOT NULL,
    [IsDiscontinued]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrders] (
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(3)    NOT NULL,
    [IsCancelled]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([CompanyId], [OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrderLines] (
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [LineNumber]   INT             NOT NULL,
    [ProductId]    INT             NOT NULL,
    [Description]  NVARCHAR(200)   NOT NULL,
    [Quantity]     INT             NOT NULL,
    [UnitPrice]    DECIMAL(18,4)   NOT NULL,
    CONSTRAINT [PK_ShopOrderLines] PRIMARY KEY ([CompanyId], [OrderId], [LineNumber]),
    CONSTRAINT [FK_ShopOrderLines_ShopOrders] FOREIGN KEY ([CompanyId], [OrderId])
        REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId]),
    CONSTRAINT [FK_ShopOrderLines_ShopProducts] FOREIGN KEY ([ProductId])
        REFERENCES [{{schema}}].[ShopProducts] ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrderLineAllocations] (
    [CompanyId]         INT           NOT NULL,
    [OrderId]           INT           NOT NULL,
    [LineNumber]        INT           NOT NULL,
    [AllocationId]      INT           NOT NULL,
    [AllocatedQuantity] INT           NOT NULL,
    [Notes]             NVARCHAR(400) NULL,
    CONSTRAINT [PK_ShopOrderLineAllocations] PRIMARY KEY ([CompanyId], [OrderId], [LineNumber], [AllocationId]),
    CONSTRAINT [FK_ShopOrderLineAllocations_ShopOrderLines] FOREIGN KEY ([CompanyId], [OrderId], [LineNumber])
        REFERENCES [{{schema}}].[ShopOrderLines] ([CompanyId], [OrderId], [LineNumber])
);
GO

SET IDENTITY_INSERT [{{schema}}].[ShopCustomers] ON;
INSERT INTO [{{schema}}].[ShopCustomers] ([CustomerId], [Name], [Notes])
VALUES
    (0, N'Walk-in', NULL),
    (1, N'Alice',   NULL),
    (2, N'Bob',     N'Prefers email'),
    (3, N'Carol',   NULL);
SET IDENTITY_INSERT [{{schema}}].[ShopCustomers] OFF;
GO

INSERT INTO [{{schema}}].[ShopProducts] ([ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued])
VALUES
    (1, N'Widget',  'SKU-W1',  120.0000, 0),
    (2, N'W_Bolt',  'SKU-W2',   15.5000, 0),
    (3, N'Whistle', 'SKU-W3',   12.5000, 0),
    (4, N'Anvil',   'SKU-A4',  250.0000, 1),
    (5, N'Bracket', 'SKU-B5',   80.0000, 0),
    (6, N'Zither',  'SKU-Z6', 1250.5000, 0);
GO

INSERT INTO [{{schema}}].[ShopOrders] ([CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled])
VALUES
    (1, 1, 1, '2024-11-05T09:30:00.000', 0),
    (1, 2, 2, '2025-02-14T14:05:30.250', 0),
    (1, 3, 0, '2025-03-01T08:00:00.000', 1),
    (2, 1, 3, '2024-12-31T23:59:59.999', 0),
    (2, 2, 1, '2025-06-30T12:00:00.000', 0),
    (2, 3, 0, '2023-01-15T10:10:10.100', 1);
GO

INSERT INTO [{{schema}}].[ShopOrderLines] ([CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice])
VALUES
    (1, 1,  7, 1, N'Widget, boxed',        3,  120.0000),
    (1, 1,  8, 6, N'Zither',              12, 1250.5000),
    (1, 2,  1, 2, N'W_Bolt, bag of ten',  20,   15.5000),
    (1, 2,  2, 1, N'Widget, loose',        8,  118.0000),
    (1, 3,  5, 3, N'Whistle',              9,   12.5000),
    (2, 1,  3, 4, N'Anvil, standard',      1,   99.0000),
    (2, 1,  4, 6, N'Zither, left-handed',  1, 1300.0000),
    (2, 2,  6, 5, N'Bracket',              4,   80.0000),
    (2, 3,  9, 2, N'W_Bolt, single',       6,   15.5000),
    (2, 3, 10, 4, N'Anvil, heavy',         2,  300.0000);
GO

INSERT INTO [{{schema}}].[ShopOrderLineAllocations] ([CompanyId], [OrderId], [LineNumber], [AllocationId], [AllocatedQuantity], [Notes])
VALUES
    (1, 1,  7, 1,  3, NULL),
    (1, 1,  8, 1, 10, N'partial'),
    (1, 1,  8, 2,  2, NULL),
    (1, 2,  1, 1, 20, NULL),
    (2, 1,  3, 1,  1, NULL),
    (2, 3, 10, 1,  2, N'heavy');
GO

CREATE TABLE [{{schema}}].[ShopDepartments] (
    [DepartmentId]        INT             NOT NULL,
    [ParentDepartmentId]  INT             NULL,
    [Name]                NVARCHAR(100)   NOT NULL,
    CONSTRAINT [PK_ShopDepartments] PRIMARY KEY ([DepartmentId]),
    CONSTRAINT [FK_ShopDepartments_ShopDepartments] FOREIGN KEY ([ParentDepartmentId])
        REFERENCES [{{schema}}].[ShopDepartments] ([DepartmentId])
);
GO

CREATE TABLE [{{schema}}].[ShopProductLinks] (
    [LinkId]          INT   NOT NULL,
    [FromProductId]   INT   NOT NULL,
    [ToProductId]     INT   NOT NULL,
    CONSTRAINT [PK_ShopProductLinks] PRIMARY KEY ([LinkId]),
    CONSTRAINT [FK_ShopProductLinks_From] FOREIGN KEY ([FromProductId])
        REFERENCES [{{schema}}].[ShopProducts] ([ProductId]),
    CONSTRAINT [FK_ShopProductLinks_To] FOREIGN KEY ([ToProductId])
        REFERENCES [{{schema}}].[ShopProducts] ([ProductId])
);
GO

-- Two roots; Tools descends three levels, through Hand tools and Hammers to Claw hammers.
INSERT INTO [{{schema}}].[ShopDepartments] ([DepartmentId], [ParentDepartmentId], [Name])
VALUES
    (1, NULL, N'Tools'),
    (2, 1,    N'Hand tools'),
    (3, 2,    N'Hammers'),
    (4, 3,    N'Claw hammers'),
    (5, 1,    N'Power tools'),
    (6, 5,    N'Drills'),
    (7, NULL, N'Garden'),
    (8, 7,    N'Hoses'),
    (9, 8,    N'Fittings');
GO

-- The cycle 1 -> 2 -> 3 -> 1, and a way out of it from 3 through 4 to 5, which 6 also reaches.
INSERT INTO [{{schema}}].[ShopProductLinks] ([LinkId], [FromProductId], [ToProductId])
VALUES
    (1, 1, 2),
    (2, 2, 3),
    (3, 3, 1),
    (4, 3, 4),
    (5, 4, 5),
    (6, 6, 5);
GO
