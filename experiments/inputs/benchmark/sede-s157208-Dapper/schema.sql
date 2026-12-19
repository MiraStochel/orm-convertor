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
