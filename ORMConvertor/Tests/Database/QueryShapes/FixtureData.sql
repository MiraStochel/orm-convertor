-- Read-only data of the domain the query categories of T2 are written over (decision 089,
-- the differential matrix over the categories). Both suites create it in their schema
-- right after TestSchema.sql and Differential/FixtureData.sql, from this one script, so the
-- two halves of a pair read rows made by the same statements; the {{schema}} placeholder
-- is the same one every shared file carries.
--
-- Seven tables of its own, prefixed Shop. The domain has the shape of TestSchema.sql -
-- customers, orders under a two-part key, lines under a three-part key, allocations under a
-- four-part key, products - with two tables besides that the recursive categories walk
-- (decision 113): departments, a hierarchy that names its parent, and the links between
-- products, a graph with a cycle in it. It cannot reuse the tables of TestSchema.sql:
-- seeding tables that other scenarios write to was refused when the first read-only
-- fixture was written (decision
-- 089, history), and a source that states no table - Dapper, MyBatis - reaches its table
-- from the class name by the rule of decision 050, so the class has to carry the prefix
-- too and ShopOrderLine has to find ShopOrderLines and nothing else in the database. (A
-- schema of its own was tried first and failed for exactly that reason: OrderLines in two
-- schemas is an ambiguous match the catalog refuses to guess at.)
--
-- Every ordered query of the matrix has to have a total order over the rows it returns, or
-- two correct targets could disagree about ties; and no query may order by its clustered
-- key alone, or an unordered read would come back in the same order and the dropped
-- ordering would pass unnoticed (decision 089, history). Hence:
--
--   LineNumber is unique over the whole ShopOrderLines table, and its order is not the
--   order of the primary key (CompanyId, OrderId, LineNumber) - the paged category orders
--   by it;
--   (ProductId, Quantity) is unique over ShopOrderLines - the ordering category orders by it;
--
-- and the rows are chosen against the mutation list of decision 089, category by category:
--
--   filtering       (Quantity > 5 OR UnitPrice >= 100.5) AND NOT (ProductId = 3) keeps seven
--                   of ten lines and drops three; flipped to < and <= it keeps another seven;
--   scalar param.   Quantity >= 5 keeps five lines, <= 5 the other five - the two sets differ;
--   join            two orders belong to the walk-in customer 0, so CustomerId > 0 drops
--                   their three lines and < 0 drops everything;
--   aggregation     SUM(Quantity) per product is 11, 26, 9, 3, 4, 13: three products above
--                   ten, three below, none at ten;
--   COUNT DISTINCT  product 6 has two lines in two orders that share an OrderId (1,1) and
--                   (2,1), so the distinct count of orders is one where the line count is two;
--   subquery IN     products above 100 are 1, 4 and 6, below 100 are 2, 3 and 5, and lines
--                   exist for all six;
--   scalar subquery the average product price above 1 is 288.0833; three lines are priced
--                   above it, seven below;
--   bound count     four orders have two lines and two have one, so a count of lines >= 2
--                   keeps four orders and <= 2 keeps all six;
--   EXISTS          five lines have an allocation, five have none; of the eight lines of
--                   more than one piece, four have one and four have none, which is the
--                   flag of the CASE over EXISTS;
--   circle of IN    from product 3 the links reach 1 and 4 in one step and 2 and 5 in
--                   two; seven lines belong to those four products, and the standard anvil
--                   of a single piece is the one the filter of more than one piece drops;
--   set operation   the description 'Zither' of a line with Quantity > 5 is also the name of
--                   a product above 100, so UNION meets on it and UNION ALL would not;
--   chain           that UNION, EXCEPT the products priced below 20, loses the line 'Whistle' -
--                   a row of the first member; read as a UNION (b EXCEPT c) the chain would
--                   keep it, so the two groupings differ by one row;
--   DISTINCT        ten lines over six products;
--   IN (1, 2, 3)    five lines; IN (1, 2, 5) another five;
--   collection      products 2 and 4 have four lines between them;
--   moment          three orders are placed after 2025-01-01 and three before it;
--   moment or text  the three later orders belong to three customers and Carol has none, so
--                   the constant beside the moment is her value; of the three earlier ones
--                   Bob has none;
--   LIKE 'W%'       three product names start with W; LIKE 'W!_%' ESCAPE '!' matches only
--                   W_Bolt, and would match Whistle too if the escape were lost;
--   pagination      ORDER BY LineNumber OFFSET 2 FETCH NEXT 3 is a proper slice of ten, and
--                   the unordered read comes back in key order, which is a different slice;
--   hierarchy       the departments hang under two roots, three levels deep under Tools,
--                   deeper than a fixed pair of joins reaches; Depth >= 2 keeps four of nine, flipped to
--                   <= 2 it keeps eight, and a descent from every department instead of the
--                   roots repeats the rows below them;
--   cyclic graph    the links run 1 -> 2 -> 3 -> 1 and on from 3 to 4 and 5, so a walk
--                   without its guard never ends and is stopped by the limit of recursion;
--                   guarded over its path from product 1 it reaches 2, 3, 4 and 5 and does
--                   not step back into 1;
--   key of a year   with a known customer, every year of a company holds one order; the
--                   walk-in customer's orders add a second to 2025 of company 1 and a year,
--                   2023, of their own;
--   date functions  the last order of 2024 is placed at 23:59:59.999, one hour boundary
--                   and no whole hour before the new year, and two more orders lie off the
--                   hour, so a count of boundaries and a length in whole hours differ;
--   rounding        a price of 1250.5 rounds away from zero to 1251 in SQL Server and to
--                   the even 1250 in .NET;
--   best line       every product's lines differ in quantity, so the row number of the
--                   largest is one and only one;
--   list            products 4 and 6 each have a line of a single piece beside another,
--                   which the filter of the list keeps out;
--   outer join      products 4 and 5 have no line of more than five pieces, so the left
--                   join keeps a row of nulls for each, which the filter moved from the ON
--                   into a WHERE would drop; flipped to < the join keeps other lines;
--   beyond keys     two lines are priced below their product, 118 against 120 and 99
--                   against 250, so four products keep a row of nulls; flipped to > two
--                   other lines are the matches;
--   sliced ordering four products (1, 2, 4, 6) have two lines each and two have one, so
--                   TOP (3) by the count and then by the product keeps 1, 2 and 4, a tie
--                   the second key decides; dropped, the slice is the first three groups.
--   slice with ties two lines share the second lowest price, 15.50, so TOP (2) WITH TIES by
--                   the price holds three lines; with the count one less it holds one;
--   latest by apply both orders of the walk-in customer are cancelled, so the outer apply
--                   keeps its row without an order; dropped, the filter adds Carol;
--   guarded filter  five lines have at least five pieces, and the parameter of the second
--                   filter is left out, so every product stays.
--
-- No column carries a default, so nothing unstated can reach a canonical result, and every
-- DATETIME2 value states its fraction, so the renderer's three digits are the column's.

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

-- The walk-in customer has the key 0, which the join category's filter CustomerId > 0 is
-- there to exclude; the key column is an identity, as the entities of the domain state it,
-- so the values are inserted explicitly.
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
