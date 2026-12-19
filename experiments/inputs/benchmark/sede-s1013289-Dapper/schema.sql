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
ALTER TABLE [{{schema}}].[Votes] ADD CONSTRAINT [FK_Votes_UserId] FOREIGN KEY ([UserId]) REFERENCES [{{schema}}].[Users] ([Id]);
GO
