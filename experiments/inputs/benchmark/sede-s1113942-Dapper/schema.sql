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
CREATE TABLE [{{schema}}].[SuggestedEdits] (
    [Id] INT NOT NULL,
    [PostId] INT NULL,
    [CreationDate] DATETIME NULL,
    [ApprovalDate] DATETIME NULL,
    [RejectionDate] DATETIME NULL,
    [OwnerUserId] INT NULL,
    [Comment] NVARCHAR(800) NULL,
    [Text] NVARCHAR(MAX) NULL,
    [Title] NVARCHAR(250) NULL,
    [Tags] NVARCHAR(250) NULL,
    [RevisionGUID] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_SuggestedEdits] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_AcceptedAnswerId] FOREIGN KEY ([AcceptedAnswerId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
ALTER TABLE [{{schema}}].[SuggestedEdits] ADD CONSTRAINT [FK_SuggestedEdits_PostId] FOREIGN KEY ([PostId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
