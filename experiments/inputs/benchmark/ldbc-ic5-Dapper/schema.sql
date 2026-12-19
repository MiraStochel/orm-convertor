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
CREATE TABLE [{{schema}}].[Person_knows_Person] (
    [Person1Id] BIGINT NOT NULL,
    [Person2Id] BIGINT NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    CONSTRAINT [PK_Person_knows_Person] PRIMARY KEY ([Person1Id], [Person2Id])
);
GO
ALTER TABLE [{{schema}}].[Forum_hasMember_Person] ADD CONSTRAINT [FK_Forum_hasMember_Person_Forum] FOREIGN KEY ([ForumId]) REFERENCES [{{schema}}].[Forum] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_ContainerForum] FOREIGN KEY ([ContainerForumId]) REFERENCES [{{schema}}].[Forum] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_ParentMessage] FOREIGN KEY ([ParentMessageId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_RootPost] FOREIGN KEY ([RootPostId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
