CREATE TABLE [{{schema}}].[Tags] (
    [Id] INT NOT NULL,
    [TagName] NVARCHAR(35) NULL,
    [Count] INT NULL,
    [ExcerptPostId] INT NULL,
    [WikiPostId] INT NULL,
    CONSTRAINT [PK_Tags] PRIMARY KEY ([Id])
);
GO
