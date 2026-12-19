CREATE TABLE [{{schema}}].[Person_hasInterest_Tag] (
    [PersonId] BIGINT NOT NULL,
    [TagId] BIGINT NOT NULL,
    CONSTRAINT [PK_Person_hasInterest_Tag] PRIMARY KEY ([PersonId], [TagId])
);
GO
CREATE TABLE [{{schema}}].[Person_knows_Person] (
    [Person1Id] BIGINT NOT NULL,
    [Person2Id] BIGINT NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    CONSTRAINT [PK_Person_knows_Person] PRIMARY KEY ([Person1Id], [Person2Id])
);
GO
CREATE TABLE [{{schema}}].[Tag] (
    [Id] BIGINT NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [TypeTagClassId] BIGINT NOT NULL,
    CONSTRAINT [PK_Tag] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Person_hasInterest_Tag] ADD CONSTRAINT [FK_Person_hasInterest_Tag_Tag] FOREIGN KEY ([TagId]) REFERENCES [{{schema}}].[Tag] ([Id]);
GO
