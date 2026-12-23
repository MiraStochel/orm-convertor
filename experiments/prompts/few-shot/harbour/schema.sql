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
