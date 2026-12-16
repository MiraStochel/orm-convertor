CREATE TABLE [{{schema}}].[Venues] (
    [VenueId]  INT            NOT NULL,
    [Name]     NVARCHAR(100)  NOT NULL,
    [City]     NVARCHAR(60)   NOT NULL,
    CONSTRAINT [PK_Venues] PRIMARY KEY ([VenueId])
);
GO

CREATE TABLE [{{schema}}].[Members] (
    [MemberId]  INT            NOT NULL,
    [FullName]  NVARCHAR(100)  NOT NULL,
    [City]      NVARCHAR(60)   NULL,
    [Country]   CHAR(2)        NULL,
    [JoinedAt]  DATETIME       NOT NULL,
    [IsActive]  BIT            NOT NULL,
    CONSTRAINT [PK_Members] PRIMARY KEY ([MemberId])
);
GO

CREATE TABLE [{{schema}}].[Events] (
    [EventId]      INT            NOT NULL,
    [VenueId]      INT            NOT NULL,
    [Title]        NVARCHAR(200)  NOT NULL,
    [StartsAt]     DATETIME2(0)   NOT NULL,
    [Capacity]     INT            NOT NULL,
    [IsCancelled]  BIT            NOT NULL,
    CONSTRAINT [PK_Events] PRIMARY KEY ([EventId]),
    CONSTRAINT [FK_Events_Venues] FOREIGN KEY ([VenueId]) REFERENCES [{{schema}}].[Venues] ([VenueId])
);
GO

CREATE TABLE [{{schema}}].[Tickets] (
    [TicketId]  INT            NOT NULL,
    [EventId]   INT            NOT NULL,
    [MemberId]  INT            NULL,
    [Seats]     INT            NOT NULL,
    [Price]     DECIMAL(10,2)  NOT NULL,
    [SoldAt]    DATETIME       NOT NULL,
    CONSTRAINT [PK_Tickets] PRIMARY KEY ([TicketId]),
    CONSTRAINT [FK_Tickets_Events] FOREIGN KEY ([EventId]) REFERENCES [{{schema}}].[Events] ([EventId]),
    CONSTRAINT [FK_Tickets_Members] FOREIGN KEY ([MemberId]) REFERENCES [{{schema}}].[Members] ([MemberId])
);
GO

INSERT INTO [{{schema}}].[Venues] ([VenueId], [Name], [City]) VALUES
    (1, N'Divadlo Reduta', N'Brno'),
    (2, N'Lucerna', N'Praha'),
    (3, N'Měšťanská beseda', N'Plzeň'),
    (4, N'Sono Centrum', N'Brno');
GO

INSERT INTO [{{schema}}].[Members] ([MemberId], [FullName], [City], [Country], [JoinedAt], [IsActive]) VALUES
    (1, N'Jana Dvořáková', N'Plzeň', 'CZ', '2024-11-02T09:15:00.000', 1),
    (2, N'Petr Svoboda',   N'Brno',   'CZ', '2025-01-10T17:42:08.457', 1),
    (3, N'Łukasz Nowak',   N'Plzeň', 'PL', '2025-02-20T12:00:00.003', 0),
    (4, N'Eva Malá',       NULL,     NULL, '2025-03-01T08:00:00.000', 1),
    (5, N'Tomáš Král',     N'Praha', NULL, '2025-03-15T19:20:00.000', 1);
GO

INSERT INTO [{{schema}}].[Events] ([EventId], [VenueId], [Title], [StartsAt], [Capacity], [IsCancelled]) VALUES
    (1, 1, N'Jazz Night',     '2025-04-12T20:00:00',  300, 0),
    (2, 2, N'Rock Legends',   '2025-05-03T19:30:00', 1200, 0),
    (3, 3, N'Komorní večer',  '2025-04-20T18:00:00',  120, 0),
    (4, 4, N'Electro Pulse',  '2025-06-14T22:00:00',  800, 0),
    (5, 2, N'Opera Gala',     '2025-05-20T19:00:00',  900, 1),
    (6, 1, N'Swing Brunch',   '2025-04-27T11:00:00',  150, 0);
GO

INSERT INTO [{{schema}}].[Tickets] ([TicketId], [EventId], [MemberId], [Seats], [Price], [SoldAt]) VALUES
    ( 1, 1,    1, 2, 45.00, '2025-03-31T10:20:30.127'),
    ( 2, 1,    2, 1, 45.00, '2025-03-31T10:20:30.127'),
    ( 3, 2,    1, 4, 89.90, '2025-04-01T18:05:12.583'),
    ( 4, 2,    3, 6, 79.90, '2025-04-02T09:00:00.000'),
    ( 5, 3, NULL, 1, 25.00, '2025-04-02T09:00:00.003'),
    ( 6, 4,    5, 4, 55.00, '2025-04-03T21:47:59.997'),
    ( 7, 4,    2, 2, 55.00, '2025-04-03T22:10:00.000'),
    ( 8, 6,    4, 5, 18.50, '2025-04-04T07:30:00.500'),
    ( 9, 1, NULL, 3, 45.00, '2025-04-05T12:00:00.000'),
    (10, 2,    5, 4, 89.90, '2025-04-05T12:00:00.000');
GO
