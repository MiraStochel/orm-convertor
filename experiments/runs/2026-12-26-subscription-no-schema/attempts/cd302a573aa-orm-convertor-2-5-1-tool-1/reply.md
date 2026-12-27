FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindMembersFromPilsenQuery {
public static Query findMembersFromPilsen(EntityManager em) {
    return em.createNativeQuery("""
        SELECT m.MemberId, m.FullName
        FROM {{schema}}.Members AS m
        WHERE m.City = N'Plzeň'
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM {{schema}}.Members AS m
WHERE m.City = N'Plzeň'
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLargestBookingsQuery {
public static Query findLargestBookings(EntityManager em) {
    return em.createNativeQuery("""
        SELECT TOP (3) WITH TIES t.TicketId, t.Seats
        FROM {{schema}}.Tickets AS t
        ORDER BY t.Seats DESC
        """);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
ORDER BY t.Seats DESC
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindMayEventsQuery {
public static Query findMayEvents(EntityManager em) {
    return em.createNativeQuery("""
        SELECT e.EventId, e.Title
        FROM {{schema}}.Events AS e
        WHERE e.StartsAt >= '2025-05-01T00:00:00' AND e.StartsAt < '2025-06-01T00:00:00'
        """);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT e.EventId, e.Title
FROM {{schema}}.Events AS e
WHERE e.StartsAt >= '2025-05-01T00:00:00' AND e.StartsAt < '2025-06-01T00:00:00'
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class CountOpenEventsByVenueQuery {
public static Query countOpenEventsByVenue(EntityManager em) {
    return em.createNativeQuery("""
        SELECT e.VenueId, COUNT(*) AS Events
        FROM {{schema}}.Events AS e
        WHERE e.IsCancelled = 0
        GROUP BY e.VenueId
        """);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT e.VenueId, COUNT(*) AS Events
FROM {{schema}}.Events AS e
WHERE e.IsCancelled = 0
GROUP BY e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindFirstSalePerEventQuery {
public static Query findFirstSalePerEvent(EntityManager em) {
    return em.createNativeQuery("""
        WITH x AS (
            SELECT t.TicketId AS TicketId, t.EventId AS EventId, ROW_NUMBER() OVER (PARTITION BY t.EventId ORDER BY t.SoldAt ASC, t.TicketId ASC) AS RowNumber
            FROM {{schema}}.Tickets AS t
        )
        SELECT e.EventId, x.TicketId
        FROM {{schema}}.Events AS e
        INNER JOIN x x ON x.EventId = e.EventId AND x.RowNumber <= 1
        """);
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
WITH x AS (
    SELECT t.TicketId AS TicketId, t.EventId AS EventId, ROW_NUMBER() OVER (PARTITION BY t.EventId ORDER BY t.SoldAt ASC, t.TicketId ASC) AS RowNumber
    FROM {{schema}}.Tickets AS t
)
SELECT e.EventId, x.TicketId
FROM {{schema}}.Events AS e
INNER JOIN x x ON x.EventId = e.EventId AND x.RowNumber <= 1
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Convention (unit FindTicketsSoldAt.cs, artifact CSharp): The class 'FindTicketsSoldAtQuery' hands a query over to the framework in its member 'FindTicketsSoldAt', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindMembersFromPilsen.cs, artifact CSharp): The class 'FindMembersFromPilsenQuery' hands a query over to the framework in its member 'FindMembersFromPilsen', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindEventsWithGroupBookings.cs, artifact CSharp): The class 'FindEventsWithGroupBookingsQuery' hands a query over to the framework in its member 'FindEventsWithGroupBookings', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindLargestBookings.cs, artifact CSharp): The class 'FindLargestBookingsQuery' hands a query over to the framework in its member 'FindLargestBookings', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindMayEvents.cs, artifact CSharp): The class 'FindMayEventsQuery' hands a query over to the framework in its member 'FindMayEvents', so it is read as the code around its queries and not as an entity.",
    "Convention (unit CountOpenEventsByVenue.cs, artifact CSharp): The class 'CountOpenEventsByVenueQuery' hands a query over to the framework in its member 'CountOpenEventsByVenue', so it is read as the code around its queries and not as an entity.",
    "Convention (unit FindFirstSalePerEvent.cs, artifact CSharp): The class 'FindFirstSalePerEventQuery' hands a query over to the framework in its member 'FindFirstSalePerEvent', so it is read as the code around its queries and not as an entity.",
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Failure (Venue): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Member): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Event): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Ticket): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Incompleteness (query FindTicketsSoldAt, unit FindTicketsSoldAt.cs): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.Tickets' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Failure (query FindTicketsSoldAt, unit FindTicketsSoldAt.cs, artifact JavaQuery): The scalar of the parameter 'soldAt' does not follow from what it is compared against, so the generated method cannot type it; no artifact was generated.",
    "Fallback (query FindMembersFromPilsen, unit FindMembersFromPilsen.cs, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Members', for which the output declares none: the target did not generate the entity 'Member' the table '{{schema}}.Members' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Failure (Event, query FindEventsWithGroupBookings, unit FindEventsWithGroupBookings.cs, artifact JavaQuery): The query hands over the whole row of '{{schema}}.Events', which Hibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Event' the table '{{schema}}.Events' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Fallback (query FindLargestBookings, unit FindLargestBookings.cs, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Tickets', for which the output declares none: the target did not generate the entity 'Ticket' the table '{{schema}}.Tickets' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindMayEvents, unit FindMayEvents.cs, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Events', for which the output declares none: the target did not generate the entity 'Event' the table '{{schema}}.Events' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query CountOpenEventsByVenue, unit CountOpenEventsByVenue.cs, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Events', for which the output declares none: the target did not generate the entity 'Event' the table '{{schema}}.Events' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Convention (query FindFirstSalePerEvent, unit FindFirstSalePerEvent.cs, artifact SqlQuery): CROSS APPLY onto the first 1 row(s) of 'x' is read as an inner join onto the applied SELECT with its rows numbered per value of the correlated column; the number is projected as 'RowNumber' and held to 1 in the join condition; the rows are the same.",
    "Fallback (query FindFirstSalePerEvent, unit FindFirstSalePerEvent.cs, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Tickets', for which the output declares none: the target did not generate the entity 'Ticket' the table '{{schema}}.Tickets' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindFirstSalePerEvent, unit FindFirstSalePerEvent.cs, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Events', for which the output declares none: the target did not generate the entity 'Event' the table '{{schema}}.Events' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
