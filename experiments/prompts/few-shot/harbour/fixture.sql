CREATE TABLE [{{schema}}].[Shippers] (
    [ShipperId]  INT             IDENTITY(1,1) NOT NULL,
    [FullName]   NVARCHAR(100)   NOT NULL,
    [Remarks]    NVARCHAR(400)   NULL,
    CONSTRAINT [PK_Shippers] PRIMARY KEY ([ShipperId])
);
GO
CREATE TABLE [{{schema}}].[Cargoes] (
    [CargoId]      INT             NOT NULL,
    [CargoName]    NVARCHAR(100)   NOT NULL,
    [TariffCode]   VARCHAR(32)     NOT NULL,
    [Rate]         DECIMAL(18,4)   NOT NULL,
    [IsHazardous]  BIT             NOT NULL,
    CONSTRAINT [PK_Cargoes] PRIMARY KEY ([CargoId])
);
GO
CREATE TABLE [{{schema}}].[Voyages] (
    [PortId]      INT            NOT NULL,
    [VoyageId]    INT            NOT NULL,
    [ShipperId]   INT            NOT NULL,
    [DepartedAt]  DATETIME2(3)   NOT NULL,
    [IsAborted]   BIT            NOT NULL,
    CONSTRAINT [PK_Voyages] PRIMARY KEY ([PortId], [VoyageId]),
    CONSTRAINT [FK_Voyages_Shippers] FOREIGN KEY ([ShipperId])
        REFERENCES [{{schema}}].[Shippers] ([ShipperId])
);
GO
CREATE TABLE [{{schema}}].[Containers] (
    [PortId]      INT             NOT NULL,
    [VoyageId]    INT             NOT NULL,
    [SlotNumber]  INT             NOT NULL,
    [CargoId]     INT             NOT NULL,
    [Contents]    NVARCHAR(200)   NOT NULL,
    [Pieces]      INT             NOT NULL,
    [Weight]      DECIMAL(18,4)   NOT NULL,
    CONSTRAINT [PK_Containers] PRIMARY KEY ([PortId], [VoyageId], [SlotNumber]),
    CONSTRAINT [FK_Containers_Voyages] FOREIGN KEY ([PortId], [VoyageId])
        REFERENCES [{{schema}}].[Voyages] ([PortId], [VoyageId]),
    CONSTRAINT [FK_Containers_Cargoes] FOREIGN KEY ([CargoId])
        REFERENCES [{{schema}}].[Cargoes] ([CargoId])
);
GO
SET IDENTITY_INSERT [{{schema}}].[Shippers] ON;
INSERT INTO [{{schema}}].[Shippers] ([ShipperId], [FullName], [Remarks])
VALUES
    (0, N'Port authority', NULL),
    (1, N'Baltic Lines', NULL),
    (2, N'Meridian Freight', N'Pays on arrival');
SET IDENTITY_INSERT [{{schema}}].[Shippers] OFF;
GO
INSERT INTO [{{schema}}].[Cargoes] ([CargoId], [CargoName], [TariffCode], [Rate], [IsHazardous])
VALUES
    (1, N'Timber', 'T-440', 12.5000, 0),
    (2, N'Coffee', 'C-090', 31.0000, 0),
    (3, N'Paint',  'P-320', 18.7500, 1);
GO
INSERT INTO [{{schema}}].[Voyages] ([PortId], [VoyageId], [ShipperId], [DepartedAt], [IsAborted])
VALUES
    (1, 1, 1, '2025-03-04T06:30:00.000', 0),
    (1, 2, 0, '2025-04-11T17:45:10.500', 0),
    (2, 1, 2, '2025-05-20T22:00:00.000', 1);
GO
INSERT INTO [{{schema}}].[Containers] ([PortId], [VoyageId], [SlotNumber], [CargoId], [Contents], [Pieces], [Weight])
VALUES
    (1, 1, 1, 1, N'Oak boards',    9, 180.2500),
    (1, 1, 2, 2, N'Green beans',  20, 400.0000),
    (1, 1, 3, 3, N'White enamel',  2, 250.5000),
    (1, 2, 1, 1, N'Pine beams',    4, 199.0000),
    (2, 1, 1, 3, N'Red primer',    6,  88.0000),
    (2, 1, 2, 1, N'Birch panels',  3, 250.4900);
GO
