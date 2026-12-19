CREATE TABLE [{{schema}}].[Organisation] (
    [Id] BIGINT NOT NULL,
    [Type] VARCHAR(12) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [LocationPlaceId] BIGINT NOT NULL,
    CONSTRAINT [PK_Organisation] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Person] (
    [Id] BIGINT NOT NULL,
    [FirstName] NVARCHAR(80) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [LastName] NVARCHAR(80) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Gender] VARCHAR(10) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Birthday] DATE NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    [LocationIp] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [BrowserUsed] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [LocationCityId] BIGINT NOT NULL,
    CONSTRAINT [PK_Person] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Person_knows_Person] (
    [Person1Id] BIGINT NOT NULL,
    [Person2Id] BIGINT NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    CONSTRAINT [PK_Person_knows_Person] PRIMARY KEY ([Person1Id], [Person2Id])
);
GO
CREATE TABLE [{{schema}}].[Person_workAt_Company] (
    [PersonId] BIGINT NOT NULL,
    [CompanyId] BIGINT NOT NULL,
    [WorkFrom] INT NOT NULL,
    CONSTRAINT [PK_Person_workAt_Company] PRIMARY KEY ([PersonId], [CompanyId])
);
GO
CREATE TABLE [{{schema}}].[Place] (
    [Id] BIGINT NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Type] VARCHAR(12) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [PartOfPlaceId] BIGINT NULL,
    CONSTRAINT [PK_Place] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Organisation] ADD CONSTRAINT [FK_Organisation_LocationPlace] FOREIGN KEY ([LocationPlaceId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person] ADD CONSTRAINT [FK_Person_LocationCity] FOREIGN KEY ([LocationCityId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_knows_Person] ADD CONSTRAINT [FK_Person_knows_Person_Person1] FOREIGN KEY ([Person1Id]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_knows_Person] ADD CONSTRAINT [FK_Person_knows_Person_Person2] FOREIGN KEY ([Person2Id]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_workAt_Company] ADD CONSTRAINT [FK_Person_workAt_Company_Company] FOREIGN KEY ([CompanyId]) REFERENCES [{{schema}}].[Organisation] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_workAt_Company] ADD CONSTRAINT [FK_Person_workAt_Company_Person] FOREIGN KEY ([PersonId]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Place] ADD CONSTRAINT [FK_Place_PartOfPlace] FOREIGN KEY ([PartOfPlaceId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
