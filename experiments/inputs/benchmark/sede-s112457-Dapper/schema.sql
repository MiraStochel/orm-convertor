CREATE TABLE [{{schema}}].[Posts] (
    [Id] INT NOT NULL,
    [PostTypeId] TINYINT NULL,
    [AcceptedAnswerId] INT NULL,
    [ParentId] INT NULL,
    [CreationDate] DATETIME NULL,
    [DeletionDate] DATETIME NULL,
    [Score] INT NULL,
    [ViewCount] INT NULL,
    [Body] NVARCHAR(MAX) NULL,
    [OwnerUserId] INT NULL,
    [OwnerDisplayName] NVARCHAR(40) NULL,
    [LastEditorUserId] INT NULL,
    [LastEditorDisplayName] NVARCHAR(40) NULL,
    [LastEditDate] DATETIME NULL,
    [LastActivityDate] DATETIME NULL,
    [Title] NVARCHAR(250) NULL,
    [Tags] NVARCHAR(4000) NULL,
    [AnswerCount] INT NULL,
    [CommentCount] INT NULL,
    [FavoriteCount] INT NULL,
    [ClosedDate] DATETIME NULL,
    [CommunityOwnedDate] DATETIME NULL,
    [ContentLicense] VARCHAR(30) NULL,
    CONSTRAINT [PK_Posts] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[PostTags] (
    [PostId] INT NOT NULL,
    [TagId] INT NOT NULL,
    CONSTRAINT [PK_PostTags] PRIMARY KEY ([PostId], [TagId])
);
GO
CREATE TABLE [{{schema}}].[PostTypes] (
    [Id] TINYINT NOT NULL,
    [Name] NVARCHAR(50) NULL,
    CONSTRAINT [PK_PostTypes] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Tags] (
    [Id] INT NOT NULL,
    [TagName] NVARCHAR(35) NULL,
    [Count] INT NULL,
    [ExcerptPostId] INT NULL,
    [WikiPostId] INT NULL,
    CONSTRAINT [PK_Tags] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Users] (
    [Id] INT NOT NULL,
    [Reputation] INT NULL,
    [CreationDate] DATETIME NULL,
    [DisplayName] NVARCHAR(40) NULL,
    [LastAccessDate] DATETIME NULL,
    [WebsiteUrl] NVARCHAR(200) NULL,
    [Location] NVARCHAR(100) NULL,
    [AboutMe] NVARCHAR(MAX) NULL,
    [Views] INT NULL,
    [UpVotes] INT NULL,
    [DownVotes] INT NULL,
    [ProfileImageUrl] NVARCHAR(200) NULL,
    [EmailHash] VARCHAR(32) NULL,
    [AccountId] INT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_AcceptedAnswerId] FOREIGN KEY ([AcceptedAnswerId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_LastEditorUserId] FOREIGN KEY ([LastEditorUserId]) REFERENCES [{{schema}}].[Users] ([Id]);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [{{schema}}].[Users] ([Id]);
GO
ALTER TABLE [{{schema}}].[PostTags] ADD CONSTRAINT [FK_PostTags_PostId] FOREIGN KEY ([PostId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[PostTags] ADD CONSTRAINT [FK_PostTags_TagId] FOREIGN KEY ([TagId]) REFERENCES [{{schema}}].[Tags] ([Id]);
GO
ALTER TABLE [{{schema}}].[Tags] ADD CONSTRAINT [FK_Tags_ExcerptPostId] FOREIGN KEY ([ExcerptPostId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[Tags] ADD CONSTRAINT [FK_Tags_WikiPostId] FOREIGN KEY ([WikiPostId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
