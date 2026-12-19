CREATE TABLE [{{schema}}].[Message] (
    [Id] BIGINT NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    [LocationIp] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [BrowserUsed] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Content] NVARCHAR(2000) COLLATE Latin1_General_100_BIN2 NULL,
    [ImageFile] VARCHAR(256) COLLATE Latin1_General_100_BIN2 NULL,
    [Length] INT NOT NULL,
    [CreatorPersonId] BIGINT NOT NULL,
    [LocationCountryId] BIGINT NOT NULL,
    [ParentMessageId] BIGINT NULL,
    [RootPostId] BIGINT NOT NULL,
    [ContainerForumId] BIGINT NOT NULL,
    [RootPostLanguage] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_Message] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Message_hasTag_Tag] (
    [MessageId] BIGINT NOT NULL,
    [TagId] BIGINT NOT NULL,
    CONSTRAINT [PK_Message_hasTag_Tag] PRIMARY KEY ([MessageId], [TagId])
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
CREATE TABLE [{{schema}}].[Place] (
    [Id] BIGINT NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Type] VARCHAR(12) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [PartOfPlaceId] BIGINT NULL,
    CONSTRAINT [PK_Place] PRIMARY KEY ([Id])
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
CREATE TABLE [{{schema}}].[TagClass] (
    [Id] BIGINT NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [SubclassOfTagClassId] BIGINT NULL,
    CONSTRAINT [PK_TagClass] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_CreatorPerson] FOREIGN KEY ([CreatorPersonId]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_LocationCountry] FOREIGN KEY ([LocationCountryId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_ParentMessage] FOREIGN KEY ([ParentMessageId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_RootPost] FOREIGN KEY ([RootPostId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message_hasTag_Tag] ADD CONSTRAINT [FK_Message_hasTag_Tag_Message] FOREIGN KEY ([MessageId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message_hasTag_Tag] ADD CONSTRAINT [FK_Message_hasTag_Tag_Tag] FOREIGN KEY ([TagId]) REFERENCES [{{schema}}].[Tag] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person] ADD CONSTRAINT [FK_Person_LocationCity] FOREIGN KEY ([LocationCityId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_knows_Person] ADD CONSTRAINT [FK_Person_knows_Person_Person1] FOREIGN KEY ([Person1Id]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_knows_Person] ADD CONSTRAINT [FK_Person_knows_Person_Person2] FOREIGN KEY ([Person2Id]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Place] ADD CONSTRAINT [FK_Place_PartOfPlace] FOREIGN KEY ([PartOfPlaceId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Tag] ADD CONSTRAINT [FK_Tag_TypeTagClass] FOREIGN KEY ([TypeTagClassId]) REFERENCES [{{schema}}].[TagClass] ([Id]);
GO
ALTER TABLE [{{schema}}].[TagClass] ADD CONSTRAINT [FK_TagClass_SubclassOfTagClass] FOREIGN KEY ([SubclassOfTagClassId]) REFERENCES [{{schema}}].[TagClass] ([Id]);
GO
