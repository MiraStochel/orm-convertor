FILE: BoxOffice.cs | CSharpEntity
```csharp
using System;

namespace BoxOffice;

public class Venue
{
    public int VenueId { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
}

public class Member
{
    public int MemberId { get; set; }
    public string FullName { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsActive { get; set; }
}

public class Event
{
    public int EventId { get; set; }
    public int VenueId { get; set; }
    public string Title { get; set; }
    public DateTime StartsAt { get; set; }
    public int Capacity { get; set; }
    public bool IsCancelled { get; set; }
}

public class Ticket
{
    public int TicketId { get; set; }
    public int EventId { get; set; }
    public int? MemberId { get; set; }
    public int Seats { get; set; }
    public decimal Price { get; set; }
    public DateTime SoldAt { get; set; }
}
```

FILE: FindTicketsSoldAt.cs | CSharpQuery
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindTicketsSoldAtQuery
{
    public static List<dynamic> FindTicketsSoldAt(IDbConnection connection, DateTime soldAt)
    {
        return connection.Query(
            """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = @soldAt
            """, new { soldAt }).ToList();
    }
}
```

FILE: FindMembersFromPilsen.cs | CSharpQuery
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindMembersFromPilsenQuery
{
    public static List<dynamic> FindMembersFromPilsen(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT m.MemberId, m.FullName
            FROM {{schema}}.Members AS m
            WHERE m.City = N'Plzeň'
            """).ToList();
    }
}
```

FILE: FindEventsWithGroupBookings.cs | CSharpQuery
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindEventsWithGroupBookingsQuery
{
    public static List<Event> FindEventsWithGroupBookings(IDbConnection connection)
    {
        return connection.Query<Event>(
            """
            SELECT e.*
            FROM {{schema}}.Events AS e
            INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """).ToList();
    }
}
```

FILE: FindLargestBookings.cs | CSharpQuery
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindLargestBookingsQuery
{
    public static List<dynamic> FindLargestBookings(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT TOP (3) WITH TIES t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            ORDER BY t.Seats DESC
            """).ToList();
    }
}
```

FILE: FindMayEvents.cs | CSharpQuery
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindMayEventsQuery
{
    public static List<dynamic> FindMayEvents(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT e.EventId, e.Title
            FROM {{schema}}.Events AS e
            WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
            """).ToList();
    }
}
```

FILE: CountOpenEventsByVenue.cs | CSharpQuery
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class CountOpenEventsByVenueQuery
{
    public static List<dynamic> CountOpenEventsByVenue(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT e.VenueId, COUNT(*) AS Events
            FROM {{schema}}.Events AS e
            WHERE e.IsCancelled = 0
            GROUP BY e.VenueId
            """).ToList();
    }
}
```

FILE: FindFirstSalePerEvent.cs | CSharpQuery
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindFirstSalePerEventQuery
{
    public static List<dynamic> FindFirstSalePerEvent(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT e.EventId, x.TicketId
            FROM {{schema}}.Events AS e
            CROSS APPLY (
                SELECT TOP (1) t.TicketId
                FROM {{schema}}.Tickets AS t
                WHERE t.EventId = e.EventId
                ORDER BY t.SoldAt, t.TicketId
            ) AS x
            """).ToList();
    }
}
```
