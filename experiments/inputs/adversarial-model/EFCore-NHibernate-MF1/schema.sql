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
