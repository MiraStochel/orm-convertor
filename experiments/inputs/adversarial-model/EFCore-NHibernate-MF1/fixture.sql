CREATE TABLE [{{schema}}].[Group] (
    [GroupId]  INT           NOT NULL,
    [Name]     NVARCHAR(50)  NOT NULL,
    CONSTRAINT [PK_Group] PRIMARY KEY ([GroupId])
);
GO

CREATE TABLE [{{schema}}].[User] (
    [UserId]   INT           NOT NULL,
    [Login]    NVARCHAR(50)  NOT NULL,
    [GroupId]  INT           NOT NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_User_Group_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [{{schema}}].[Group] ([GroupId])
);
GO

CREATE TABLE [{{schema}}].[Order] (
    [OrderId]     INT            NOT NULL,
    [UserId]      INT            NOT NULL,
    [Unit Price]  DECIMAL(10,2)  NOT NULL,
    [Quantity]    INT            NOT NULL,
    CONSTRAINT [PK_Order] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Order_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [{{schema}}].[User] ([UserId])
);
GO

CREATE TABLE [{{schema}}].[Setting] (
    [Key]    NVARCHAR(50)   NOT NULL,
    [Value]  NVARCHAR(200)  NULL,
    CONSTRAINT [PK_Setting] PRIMARY KEY ([Key])
);
GO

CREATE TABLE [{{schema}}].[Products] (
    [ProductId]  INT            NOT NULL,
    [Name]       NVARCHAR(100)  NOT NULL,
    [Version]    ROWVERSION     NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId])
);
GO

INSERT INTO [{{schema}}].[Group] ([GroupId], [Name]) VALUES
    (1, N'Staff'),
    (2, N'Guests');
GO

INSERT INTO [{{schema}}].[User] ([UserId], [Login], [GroupId]) VALUES
    (1, N'ann', 1),
    (2, N'bob', 2),
    (3, N'cyril', 1);
GO

INSERT INTO [{{schema}}].[Order] ([OrderId], [UserId], [Unit Price], [Quantity]) VALUES
    (10, 1, 12.50, 2),
    (11, 2, 3.00, 5),
    (12, 3, 100.00, 1),
    (13, 1, 7.25, 4);
GO

INSERT INTO [{{schema}}].[Setting] ([Key], [Value]) VALUES
    (N'theme', N'dark'),
    (N'lang', N'cs'),
    (N'limit', NULL);
GO

INSERT INTO [{{schema}}].[Products] ([ProductId], [Name]) VALUES
    (1, N'Anvil'),
    (2, N'Bolt'),
    (3, N'Clamp');
GO
