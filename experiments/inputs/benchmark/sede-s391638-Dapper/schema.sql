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
