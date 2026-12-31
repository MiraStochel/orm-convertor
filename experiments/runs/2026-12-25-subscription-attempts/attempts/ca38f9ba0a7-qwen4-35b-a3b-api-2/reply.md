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
    @Column(name = "VenueId", nullable = false)
    private int venueId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "City", nullable = false, length = 60)
    private String city;

    public int getVenueId() {
        return venueId;
    }

    public void setVenueId(int venueId) {
        this.venueId = venueId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }
}
```

FILE: Member.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private int memberId;

    @Column(name = "FullName", nullable = false, length = 100)
    private String fullName;

    @Column(name = "City", length = 60)
    private String city;

    @Column(name = "Country", length = 2)
    private String country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime joinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    public int getMemberId() {
        return memberId;
    }

    public void setMemberId(int memberId) {
        this.memberId = memberId;
    }

    public String getFullName() {
        return fullName;
    }

    public void setFullName(String fullName) {
        this.fullName = fullName;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public LocalDateTime getJoinedAt() {
        return joinedAt;
    }

    public void setJoinedAt(LocalDateTime joinedAt) {
        this.joinedAt = joinedAt;
    }

    public boolean isIsActive() {
        return isActive;
    }

    public void setIsActive(boolean isActive) {
        this.isActive = isActive;
    }
}
```

FILE: Event.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private int eventId;

    @Column(name = "VenueId", nullable = false)
    private int venueId;

    @Column(name = "Title", nullable = false, length = 200)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private int capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean isCancelled;

    public int getEventId() {
        return eventId;
    }

    public void setEventId(int eventId) {
        this.eventId = eventId;
    }

    public int getVenueId() {
        return venueId;
    }

    public void setVenueId(int venueId) {
        this.venueId = venueId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public LocalDateTime getStartsAt() {
        return startsAt;
    }

    public void setStartsAt(LocalDateTime startsAt) {
        this.startsAt = startsAt;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int capacity) {
        this.capacity = capacity;
    }

    public boolean isIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.isCancelled = isCancelled;
    }
}
```

FILE: Ticket.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {

    @Id
    @Column(name = "TicketId", nullable = false)
    private int ticketId;

    @Column(name = "EventId", nullable = false)
    private int eventId;

    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "Seats", nullable = false)
    private int seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime soldAt;

    public int getTicketId() {
        return ticketId;
    }

    public void setTicketId(int ticketId) {
        this.ticketId = ticketId;
    }

    public int getEventId() {
        return eventId;
    }

    public void setEventId(int eventId) {
        this.eventId = eventId;
    }

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer memberId) {
        this.memberId = memberId;
    }

    public int getSeats() {
        return seats;
    }

    public void setSeats(int seats) {
        this.seats = seats;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public LocalDateTime getSoldAt() {
        return soldAt;
    }

    public void setSoldAt(LocalDateTime soldAt) {
        this.soldAt = soldAt;
    }
}
```

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAtQuery {

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        Query query = em.createQuery(
                "SELECT t.ticketId, t.seats FROM Ticket t WHERE t.soldAt = :soldAt");
        query.setParameter("soldAt", soldAt);
        return query;
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```
SELECT t.ticketId, t.seats FROM Ticket t WHERE t.soldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    // The Czech city name "Plzeň"; written with an escape so the source stays pure ASCII.
    public static Query FindMembersFromPilsen(EntityManager em) {
        Query query = em.createQuery(
                "SELECT m.memberId, m.fullName FROM Member m WHERE m.city = :city");
        query.setParameter("city", "Plze\u0148");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
SELECT m.memberId, m.fullName FROM Member m WHERE m.city = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "SELECT e FROM Event e, Ticket t WHERE t.eventId = e.eventId AND t.seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
SELECT e FROM Event e, Ticket t WHERE t.eventId = e.eventId AND t.seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery("""
                SELECT TOP (3) WITH TIES t.TicketId, t.Seats
                FROM {{schema}}.Tickets AS t
                ORDER BY t.Seats DESC
                """);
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
import java.time.LocalDateTime;

public class FindMayEventsQuery {

    public static Query FindMayEvents(EntityManager em) {
        Query query = em.createQuery(
                "SELECT e.eventId, e.title FROM Event e WHERE e.startsAt >= :startDate AND e.startsAt < :endDate");
        query.setParameter("startDate", LocalDateTime.of(2025, 5, 1, 0, 0));
        query.setParameter("endDate", LocalDateTime.of(2025, 6, 1, 0, 0));
        return query;
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
SELECT e.eventId, e.title FROM Event e WHERE e.startsAt >= :startDate AND e.startsAt < :endDate
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        return em.createNativeQuery("""
                SELECT e.VenueId, COUNT(*) AS Events
                FROM {{schema}}.Events AS e
                WHERE e.IsCancelled = 0
                GROUP BY e.VenueId
                """);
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
        return em.createNativeQuery("""
                SELECT e.EventId, x.TicketId
                FROM {{schema}}.Events AS e
                CROSS APPLY (
                    SELECT TOP (1) t.TicketId
                    FROM {{schema}}.Tickets AS t
                    WHERE t.EventId = e.EventId
                    ORDER BY t.SoldAt, t.TicketId
                ) AS x
                """);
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
  "model": "Claude (Anthropic); the exact model version is not stated to me in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the input namespace is BoxOffice, so every file uses 'package BoxOffice;'. The 'package Shop;' in the instructions was read as the illustrative placeholder for 'the namespace of the input'.",
    "Query classes keep the input class names (FindTicketsSoldAtQuery, FindMembersFromPilsenQuery, ...) and each file is named after its class; the static methods keep the input method names verbatim in C# PascalCase spelling (FindTicketsSoldAt, CountOpenEventsByVenue, ...).",
    "Type mapping: C# int -> int (Integer when nullable), string -> String, bool -> boolean (BIT), decimal(10,2) -> java.math.BigDecimal, System.DateTime -> java.time.LocalDateTime (Members.JoinedAt, Events.StartsAt, Tickets.SoldAt). Only columns are mapped; no associations, no composite keys, no DDL, no enum or converter.",
    "FindTicketsSoldAt's parameter 'soldAt' is typed java.time.LocalDateTime, the Java counterpart of the C# DateTime parameter; it is bound to the DATETIME column as a timestamp.",
    "FindMayEvents has no source parameters, so its two date bounds ('2025-05-01' and '2025-06-01') became named parameters :startDate / :endDate that the method binds to LocalDateTime values (2025-05-01T00:00 and 2025-06-01T00:00), since JPQL has no date literals; the compared values are identical.",
    "FindMembersFromPilsen: the N'Plzeň' literal is bound as a named parameter ':city' instead of being inlined, so the driver sends it as NVARCHAR (sendStringParametersAsUnicode = true) as the N'...' literal did; the character 'ň' is written as the escape 'Plze\\u0148' so that the Java source is pure ASCII and cannot be corrupted by an unexpected source encoding.",
    "FindLargestBookings (SELECT TOP (3) WITH TIES) and FindFirstSalePerEvent (CROSS APPLY with SELECT TOP (1) ... ORDER BY) are not expressible in JPQL, so they are native SQL, copied verbatim (including the {{schema}} prefix) so the same rows, and the same tie row order, come back.",
    "CountOpenEventsByVenue is native SQL as well: SQL Server COUNT(*) yields int, while JPQL COUNT() yields Long, which could differ in a value-by-value comparison; the native statement keeps Integer.",
    "FindEventsWithGroupBookings keeps the row multiplicity of the source INNER JOIN (an event with several qualifying tickets is returned once per ticket), so no DISTINCT and no EXISTS are used; the join is written in the portable cross-join form 'FROM Event e, Ticket t WHERE t.eventId = e.eventId' rather than 'JOIN ... ON' for unrelated entities, which plain JPQL does not define.",
    "Every table reference (in @Table annotations and in native SQL text) carries the schema '{{schema}}'; no catalog, no quoting, no identity generation is declared since the caller neither generates nor validates a schema.",
    "Projection queries return jakarta.persistence.Query (rows are Object[] in the order of the source select list); only FindEventsWithGroupBookings returns entities, as TypedQuery<Event>."
  ]
}
```