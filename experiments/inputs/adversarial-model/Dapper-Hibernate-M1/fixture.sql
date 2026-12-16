CREATE TABLE [{{schema}}].[Country] (
    [CountryId]  INT            NOT NULL,
    [Name]       NVARCHAR(50)   NOT NULL,
    [IsoCode]    VARCHAR(2)     NOT NULL,
    CONSTRAINT [PK_Country] PRIMARY KEY ([CountryId])
);
GO

CREATE TABLE [{{schema}}].[Address] (
    [AddressId]  INT            NOT NULL,
    [City]       NVARCHAR(50)   NOT NULL,
    [Country]    INT            NOT NULL,
    CONSTRAINT [PK_Address] PRIMARY KEY ([AddressId]),
    CONSTRAINT [FK_Address_Country] FOREIGN KEY ([Country]) REFERENCES [{{schema}}].[Country] ([CountryId])
);
GO

CREATE TABLE [{{schema}}].[Customer] (
    [CustomerId] INT            NOT NULL,
    [Name]       NVARCHAR(100)  NOT NULL,
    [Address]    INT            NULL,
    CONSTRAINT [PK_Customer] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK_Customer_Address] FOREIGN KEY ([Address]) REFERENCES [{{schema}}].[Address] ([AddressId])
);
GO

CREATE TABLE [{{schema}}].[Invoice] (
    [InvoiceId]  INT            NOT NULL,
    [Customer]   INT            NOT NULL,
    [IssuedAt]   DATETIME2(0)   NOT NULL,
    [PaidAt]     DATETIME2(0)   NULL,
    [Total]      DECIMAL(18,2)  NOT NULL,
    CONSTRAINT [PK_Invoice] PRIMARY KEY ([InvoiceId]),
    CONSTRAINT [FK_Invoice_Customer] FOREIGN KEY ([Customer]) REFERENCES [{{schema}}].[Customer] ([CustomerId])
);
GO

INSERT INTO [{{schema}}].[Country] ([CountryId], [Name], [IsoCode])
VALUES (1, N'Czechia', 'CZ'), (2, N'Slovakia', 'SK'), (3, N'Austria', 'AT');
GO

INSERT INTO [{{schema}}].[Address] ([AddressId], [City], [Country])
VALUES (10, N'Prague', 1), (11, N'Brno', 1), (12, N'Bratislava', 2), (13, N'Vienna', 3), (14, N'Ostrava', 1);
GO

INSERT INTO [{{schema}}].[Customer] ([CustomerId], [Name], [Address])
VALUES (1, N'Alpha', 10), (2, N'Beta', 12), (3, N'Gamma', NULL), (4, N'Delta', 11), (5, N'Epsilon', 13);
GO

INSERT INTO [{{schema}}].[Invoice] ([InvoiceId], [Customer], [IssuedAt], [PaidAt], [Total])
VALUES
    (100, 1, '2024-12-15T10:00:00', '2025-01-10T09:00:00', 1200.00),
    (101, 1, '2025-02-01T08:30:00', NULL,                   300.00),
    (102, 2, '2025-01-05T12:00:00', '2025-01-20T12:00:00',  450.50),
    (103, 3, '2025-03-01T00:00:00', NULL,                    99.90),
    (104, 4, '2024-11-30T16:45:00', '2024-12-02T10:00:00',  800.00),
    (105, 5, '2025-01-01T00:00:00', NULL,                   150.00),
    (106, 4, '2024-12-31T23:00:00', NULL,                    75.00);
GO
