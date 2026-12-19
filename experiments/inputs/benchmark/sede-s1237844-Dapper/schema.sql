CREATE TABLE [{{schema}}].[PostTags] (
    [PostId] INT NOT NULL,
    [TagId] INT NOT NULL,
    CONSTRAINT [PK_PostTags] PRIMARY KEY ([PostId], [TagId])
);
GO
CREATE TABLE [{{schema}}].[Tags] (
    [Id] INT NOT NULL,
    [TagName] NVARCHAR(35) NULL,
    [Count] INT NULL,
    [ExcerptPostId] INT NULL,
    [WikiPostId] INT NULL,
    CONSTRAINT [PK_Tags] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[PostTags] ADD CONSTRAINT [FK_PostTags_TagId] FOREIGN KEY ([TagId]) REFERENCES [{{schema}}].[Tags] ([Id]);
GO
