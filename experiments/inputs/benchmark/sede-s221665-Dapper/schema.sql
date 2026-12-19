CREATE TABLE [{{schema}}].[PostLinks] (
    [Id] BIGINT NOT NULL,
    [CreationDate] DATETIME NULL,
    [PostId] INT NULL,
    [RelatedPostId] INT NULL,
    [LinkTypeId] TINYINT NULL,
    CONSTRAINT [PK_PostLinks] PRIMARY KEY ([Id])
);
GO
