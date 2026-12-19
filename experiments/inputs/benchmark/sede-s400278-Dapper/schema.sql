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
