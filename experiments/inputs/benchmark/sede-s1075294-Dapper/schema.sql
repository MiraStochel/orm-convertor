CREATE TABLE [{{schema}}].[PostHistory] (
    [Id] INT NOT NULL,
    [PostHistoryTypeId] TINYINT NULL,
    [PostId] INT NULL,
    [RevisionGUID] UNIQUEIDENTIFIER NULL,
    [CreationDate] DATETIME NULL,
    [UserId] INT NULL,
    [UserDisplayName] NVARCHAR(40) NULL,
    [Comment] NVARCHAR(400) NULL,
    [Text] NVARCHAR(MAX) NULL,
    [ContentLicense] VARCHAR(30) NULL,
    CONSTRAINT [PK_PostHistory] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[PostLinks] (
    [Id] BIGINT NOT NULL,
    [CreationDate] DATETIME NULL,
    [PostId] INT NULL,
    [RelatedPostId] INT NULL,
    [LinkTypeId] TINYINT NULL,
    CONSTRAINT [PK_PostLinks] PRIMARY KEY ([Id])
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
ALTER TABLE [{{schema}}].[PostHistory] ADD CONSTRAINT [FK_PostHistory_PostId] FOREIGN KEY ([PostId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[PostLinks] ADD CONSTRAINT [FK_PostLinks_PostId] FOREIGN KEY ([PostId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[PostLinks] ADD CONSTRAINT [FK_PostLinks_RelatedPostId] FOREIGN KEY ([RelatedPostId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_AcceptedAnswerId] FOREIGN KEY ([AcceptedAnswerId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
