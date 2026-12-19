FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {

    @Id
    @Column(name = "VenueId")
    private int venueId;

    @Column(name = "Name")
    private String name;

    @Column(name = "City")
    private String city;

    public int getVenueId() { return venueId; }
    public void setVenueId(int venueId) { this.venueId = venueId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }
}
```

FILE: Member.java | JavaEntity
```java
package BoxOffice;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId")
    private int memberId;

    @Column(name = "FullName")
    private String fullName;

    @Column(name = "City")
    private String city;

    @Column(name = "Country")
    private String country;

    @Column(name = "JoinedAt")
    private LocalDateTime joinedAt;

    @Column(name = "IsActive")
    private boolean isActive;

    public int getMemberId() { return memberId; }
    public void setMemberId(int memberId) { this.memberId = memberId; }

    public String getFullName() { return fullName; }
    public void setFullName(String fullName) { this.fullName = fullName; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }

    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }

    public LocalDateTime getJoinedAt() { return joinedAt; }
    public void setJoinedAt(LocalDateTime joinedAt) { this.joinedAt = joinedAt; }

    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }
}
```

FILE: Event.java | JavaEntity
```java
package BoxOffice;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId")
    private int eventId;

    @Column(name = "VenueId")
    private int venueId;

    @Column(name = "Title")
    private String title;

    @Column(name = "StartsAt")
    private LocalDateTime startsAt;

    @Column(name = "Capacity")
    private int capacity;

    @Column(name = "IsCancelled")
    private boolean isCancelled;

    public int getEventId() { return eventId; }
    public void setEventId(int eventId) { this.eventId = eventId; }

    public int getVenueId() { return venueId; }
    public void setVenueId(int venueId) { this.venueId = venueId; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public LocalDateTime getStartsAt() { return startsAt; }
    public void setStartsAt(LocalDateTime startsAt) { this.startsAt = startsAt; }

    public int getCapacity() { return capacity; }
    public void setCapacity(int capacity) { this.capacity = capacity; }

    public boolean getIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
}
```

FILE: Ticket.java | JavaEntity
```java
package BoxOffice;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {

    @Id
    @Column(name = "TicketId")
    private int ticketId;

    @Column(name = "EventId")
    private int eventId;

    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "Seats")
    private int seats;

    @Column(name = "Price")
    private BigDecimal price;

    @Column(name = "SoldAt")
    private LocalDateTime soldAt;

    public int getTicketId() { return ticketId; }
    public void setTicketId(int ticketId) { this.ticketId = ticketId; }

    public int getEventId() { return eventId; }
    public void setEventId(int eventId) { this.eventId = eventId; }

    public Integer getMemberId() { return memberId; }
    public void setMemberId(Integer memberId) { this.memberId = memberId; }

    public int getSeats() { return seats; }
    public void setSeats(int seats) { this.seats = seats; }

    public BigDecimal getPrice() { return price; }
    public void setPrice(BigDecimal price) { this.price = price; }

    public LocalDateTime getSoldAt() { return soldAt; }
    public void setSoldAt(LocalDateTime soldAt) { this.soldAt = soldAt; }
}
```

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package BoxOffice;

import java.time.LocalDateTime;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketsSoldAtQuery {

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        String jpql = """
            SELECT t.ticketId, t.seats
            FROM Ticket t
            WHERE t.soldAt = :soldAt
            """;
        return em.createQuery(jpql).setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```text
SELECT t.ticketId, t.seats
FROM Ticket t
WHERE t.soldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        String sql = """
            SELECT m.MemberId, m.FullName
            FROM {{schema}}.Members AS m
            WHERE m.City = N'Plze\u0148'
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindMembersFromPilsen.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM {{schema}}.Members AS m
WHERE m.City = N'Plzeň'
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        String jpql = """
            SELECT e
            FROM Event e, Ticket t
            WHERE t.eventId = e.eventId AND t.seats >= 4
            """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```text
SELECT e
FROM Event e, Ticket t
WHERE t.eventId = e.eventId AND t.seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    public static Query FindLargestBookings(EntityManager em) {
        String sql = """
            SELECT TOP (3) WITH TIES t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            ORDER BY t.Seats DESC
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindLargestBookings.sql | SqlQuery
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

public class FindMayEventsQuery {

    public static Query FindMayEvents(EntityManager em) {
        String sql = """
            SELECT e.EventId, e.Title
            FROM {{schema}}.Events AS e
            WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindMayEvents.sql | SqlQuery
```sql
SELECT e.EventId, e.Title
FROM {{schema}}.Events AS e
WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        String sql = """
            SELECT e.VenueId, COUNT(*) AS Events
            FROM {{schema}}.Events AS e
            WHERE e.IsCancelled = 0
            GROUP BY e.VenueId
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: CountOpenEventsByVenue.sql | SqlQuery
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

public class FindFirstSalePerEventQuery {

    public static Query FindFirstSalePerEvent(EntityManager em) {
        String sql = """
            SELECT e.EventId, x.TicketId
            FROM {{schema}}.Events AS e
            CROSS APPLY (
                SELECT TOP (1) t.TicketId
                FROM {{schema}}.Tickets AS t
                WHERE t.EventId = e.EventId
                ORDER BY t.SoldAt, t.TicketId
            ) AS x
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindFirstSalePerEvent.sql | SqlQuery
```sql
SELECT e.EventId, x.TicketId
FROM {{schema}}.Events AS e
CROSS APPLY (
    SELECT TOP (1) t.TicketId
    FROM {{schema}}.Tickets AS t
    WHERE t.EventId = e.EventId
    ORDER BY t.SoldAt, t.TicketId
) AS x
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is BoxOffice, the namespace of the input.",
    "Table names are Venues, Members, Events and Tickets in {{schema}}. The Venues table name is not in the input and is assumed.",
    "Column names equal the property names of the C# classes. Primary keys are VenueId, MemberId, EventId and TicketId, not generated by the database.",
    "Type mapping: int to int (Integer for nullable), string to String, DateTime to LocalDateTime (datetime2), decimal to BigDecimal, bool to boolean (bit).",
    "Entities use field access with annotations on fields. Entity names equal the class names.",
    "Boolean fields keep the names isCancelled and isActive; their getters are getIsCancelled and getIsActive, following the input property names.",
    "Query classes are named with the Query suffix as in the input (for example FindTicketsSoldAtQuery), so each Java file is named after its class. The JPQL and SQL files are named after the method, as the rules require.",
    "FindTicketsSoldAt is JPQL and returns Object[] rows of (ticketId, seats); the soldAt parameter is a LocalDateTime.",
    "FindEventsWithGroupBookings is JPQL with a theta join. Like the Dapper query over the join, it returns one Event per matching ticket, so duplicates are kept (no DISTINCT).",
    "FindMembersFromPilsen is native SQL. JPQL has no national string literal (N'...'), and the literal Plzeň is compared against nvarchar data, so the native form keeps the exact SQL semantics. Its Java file writes the ň as the unicode escape \\u0148.",
    "FindLargestBookings is native SQL because JPQL cannot express TOP (n) WITH TIES.",
    "FindMayEvents is native SQL because JPQL cannot compare a datetime attribute with a string date literal. The ISO date literals are passed to SQL Server unchanged.",
    "CountOpenEventsByVenue is native SQL. A JPQL COUNT would return Long, while SQL Server COUNT(*) returns int, which Dapper also yields as Integer. Native SQL keeps the value types identical.",
    "FindFirstSalePerEvent is native SQL because JPQL cannot express CROSS APPLY with TOP.",
    "Native queries have no JpqlQuery file, since no JPQL text is executed for them. Their SQL is given as a SqlQuery file, and the same SQL is inlined in the Java file.",
    "Projection methods return jakarta.persistence.Query and rows are Object[] in select-list order. The find-events method returns TypedQuery<Event>.",
    "Text blocks are used for the query text; the compile target is Java 25 as the rules state.",
    "The Events table has exactly the six columns of the Event class, so e.* in the Dapper query maps to the Event entity as in Dapper."
  ]
}
```