CREATE TABLE [{{schema}}].[Tags] (
    [Id] INT NOT NULL,
    [TagName] NVARCHAR(35) NULL,
    [Count] INT NULL,
    [ExcerptPostId] INT NULL,
    [WikiPostId] INT NULL,
    CONSTRAINT [PK_Tags] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[TagSynonyms] (
    [Id] INT NOT NULL,
    [SourceTagName] NVARCHAR(35) NULL,
    [TargetTagName] NVARCHAR(35) NULL,
    [CreationDate] DATETIME NULL,
    [OwnerUserId] INT NULL,
    [AutoRenameCount] INT NULL,
    [LastAutoRename] DATETIME NULL,
    [Score] INT NULL,
    [ApprovedByUserId] INT NULL,
    [ApprovalDate] DATETIME NULL,
    CONSTRAINT [PK_TagSynonyms] PRIMARY KEY ([Id])
);
GO
