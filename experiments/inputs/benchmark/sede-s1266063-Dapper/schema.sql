CREATE TABLE [{{schema}}].[Badges] (
    [Id] INT NOT NULL,
    [UserId] INT NULL,
    [Name] NVARCHAR(50) NULL,
    [Date] DATETIME NULL,
    [Class] TINYINT NULL,
    [TagBased] BIT NULL,
    CONSTRAINT [PK_Badges] PRIMARY KEY ([Id])
);
GO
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
CREATE TABLE [{{schema}}].[Votes] (
    [Id] INT NOT NULL,
    [PostId] INT NULL,
    [VoteTypeId] TINYINT NULL,
    [UserId] INT NULL,
    [CreationDate] DATETIME NULL,
    [BountyAmount] INT NULL,
    CONSTRAINT [PK_Votes] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Badges] ADD CONSTRAINT [FK_Badges_UserId] FOREIGN KEY ([UserId]) REFERENCES [{{schema}}].[Users] ([Id]);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_AcceptedAnswerId] FOREIGN KEY ([AcceptedAnswerId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_LastEditorUserId] FOREIGN KEY ([LastEditorUserId]) REFERENCES [{{schema}}].[Users] ([Id]);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [{{schema}}].[Users] ([Id]);
GO
ALTER TABLE [{{schema}}].[Votes] ADD CONSTRAINT [FK_Votes_PostId] FOREIGN KEY ([PostId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[Votes] ADD CONSTRAINT [FK_Votes_UserId] FOREIGN KEY ([UserId]) REFERENCES [{{schema}}].[Users] ([Id]);
GO
