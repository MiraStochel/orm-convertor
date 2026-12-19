CREATE TABLE [{{schema}}].[Forum] (
    [Id] BIGINT NOT NULL,
    [Title] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    [ModeratorPersonId] BIGINT NULL,
    CONSTRAINT [PK_Forum] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Forum_hasMember_Person] (
    [ForumId] BIGINT NOT NULL,
    [PersonId] BIGINT NOT NULL,
    [JoinDate] DATETIME2(3) NOT NULL,
    CONSTRAINT [PK_Forum_hasMember_Person] PRIMARY KEY ([ForumId], [PersonId])
);
GO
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
CREATE TABLE [{{schema}}].[Place] (
    [Id] BIGINT NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Type] VARCHAR(12) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [PartOfPlaceId] BIGINT NULL,
    CONSTRAINT [PK_Place] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Forum] ADD CONSTRAINT [FK_Forum_ModeratorPerson] FOREIGN KEY ([ModeratorPersonId]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Forum_hasMember_Person] ADD CONSTRAINT [FK_Forum_hasMember_Person_Forum] FOREIGN KEY ([ForumId]) REFERENCES [{{schema}}].[Forum] ([Id]);
GO
ALTER TABLE [{{schema}}].[Forum_hasMember_Person] ADD CONSTRAINT [FK_Forum_hasMember_Person_Person] FOREIGN KEY ([PersonId]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_ContainerForum] FOREIGN KEY ([ContainerForumId]) REFERENCES [{{schema}}].[Forum] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_CreatorPerson] FOREIGN KEY ([CreatorPersonId]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_LocationCountry] FOREIGN KEY ([LocationCountryId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_ParentMessage] FOREIGN KEY ([ParentMessageId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_RootPost] FOREIGN KEY ([RootPostId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person] ADD CONSTRAINT [FK_Person_LocationCity] FOREIGN KEY ([LocationCityId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Place] ADD CONSTRAINT [FK_Place_PartOfPlace] FOREIGN KEY ([PartOfPlaceId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
