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
ALTER TABLE [{{schema}}].[Badges] ADD CONSTRAINT [FK_Badges_UserId] FOREIGN KEY ([UserId]) REFERENCES [{{schema}}].[Users] ([Id]);
GO
