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
