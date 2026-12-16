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

INSERT INTO [{{schema}}].[Members] ([MemberId], [FullName], [City]) VALUES
    (1, N'Jana Dvořáková', N'Plzeň'),
    (2, N'Petr Svoboda',   N'Brno'),
    (3, N'Łukasz Nowak',   N'Plzeň'),
    (4, N'Eva Malá',       NULL),
    (5, N'Tomáš Král',     N'Praha');
GO

INSERT INTO [{{schema}}].[Events] ([EventId], [VenueId], [Title], [StartsAt], [Capacity], [IsCancelled]) VALUES
    (1, 1, N'Jazz Night',     '2025-04-12T20:00:00',  300, 0),
    (2, 2, N'Rock Legends',   '2025-05-03T19:30:00', 1200, 0),
    (3, 3, N'Komorní večer',  '2025-04-20T18:00:00',  120, 0),
    (4, 4, N'Electro Pulse',  '2025-06-14T22:00:00',  800, 0),
    (5, 2, N'Opera Gala',     '2025-05-20T19:00:00',  900, 1),
    (6, 1, N'Swing Brunch',   '2025-04-27T11:00:00',  150, 0);
GO

INSERT INTO [{{schema}}].[Tickets] ([TicketId], [EventId], [MemberId], [Seats], [Price]) VALUES
    ( 1, 1,    1, 2, 45.00),
    ( 2, 1,    2, 1, 45.00),
    ( 3, 2,    1, 4, 89.90),
    ( 4, 2,    3, 6, 79.90),
    ( 5, 3, NULL, 1, 25.00),
    ( 6, 4,    5, 4, 55.00),
    ( 7, 4,    2, 2, 55.00),
    ( 8, 6,    4, 5, 18.50),
    ( 9, 1, NULL, 3, 45.00),
    (10, 2,    5, 4, 89.90);
GO
