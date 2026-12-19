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
CREATE TABLE [{{schema}}].[PostTypes] (
    [Id] TINYINT NOT NULL,
    [Name] NVARCHAR(50) NULL,
    CONSTRAINT [PK_PostTypes] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Posts] ADD CONSTRAINT [FK_Posts_AcceptedAnswerId] FOREIGN KEY ([AcceptedAnswerId]) REFERENCES [{{schema}}].[Posts] ([Id]);
GO
