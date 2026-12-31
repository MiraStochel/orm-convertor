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
import java.time.Instant;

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
    private Instant joinedAt;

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

    public Instant getJoinedAt() {
        return joinedAt;
    }

    public void setJoinedAt(Instant joinedAt) {
        this.joinedAt = joinedAt;
    }

    public boolean getIsActive() {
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
import java.time.Instant;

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
    private Instant startsAt;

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

    public Instant getStartsAt() {
        return startsAt;
    }

    public void setStartsAt(Instant startsAt) {
        this.startsAt = startsAt;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int capacity) {
        this.capacity = capacity;
    }

    public boolean getIsCancelled() {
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
import java.time.Instant;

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
    private Instant soldAt;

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

    public Instant getSoldAt() {
        return soldAt;
    }

    public void setSoldAt(Instant soldAt) {
        this.soldAt = soldAt;
    }
}
```

FILE: FindTicketsSoldAt.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.Instant;

public class FindTicketsSoldAt {

    public static Query findTicketsSoldAt(EntityManager em, Instant soldAt) {
        Query query = em.createQuery(
                "select t.ticketId, t.seats from Ticket t where t.soldAt = :soldAt");
        query.setParameter("soldAt", soldAt);
        return query;
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery

```
select t.ticketId, t.seats from Ticket t where t.soldAt = :soldAt
```

FILE: FindMembersFromPilsen.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsen {

    public static Query findMembersFromPilsen(EntityManager em) {
        return em.createQuery(
                "select m.memberId, m.fullName from Member m where m.city = 'Plzeň'");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery

```
select m.memberId, m.fullName from Member m where m.city = 'Plzeň'
```

FILE: FindEventsWithGroupBookings.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookings {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "select e from Event e inner join Ticket t on t.eventId = e.eventId where t.seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery

```
select e from Event e inner join Ticket t on t.eventId = e.eventId where t.seats >= 4
```

FILE: FindLargestBookings.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookings {

    public static Query findLargestBookings(EntityManager em) {
        return em.createNativeQuery(
                "SELECT TOP (3) WITH TIES t.TicketId, t.Seats "
                + "FROM {{schema}}.Tickets AS t "
                + "ORDER BY t.Seats DESC");
    }
}
```

FILE: FindLargestBookings.sql | SqlQuery

```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
ORDER BY t.Seats DESC
```

FILE: FindMayEvents.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEvents {

    public static Query findMayEvents(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.EventId, e.Title "
                + "FROM {{schema}}.Events AS e "
                + "WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'");
    }
}
```

FILE: FindMayEvents.sql | SqlQuery

```sql
SELECT e.EventId, e.Title
FROM {{schema}}.Events AS e
WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
```

FILE: CountOpenEventsByVenue.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenue {

    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createQuery(
                "select e.venueId, count(*) from Event e where e.isCancelled = false group by e.venueId");
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery

```
select e.venueId, count(*) from Event e where e.isCancelled = false group by e.venueId
```

FILE: FindFirstSalePerEvent.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEvent {

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.EventId, x.TicketId "
                + "FROM {{schema}}.Events AS e "
                + "CROSS APPLY ( "
                + "    SELECT TOP (1) t.TicketId "
                + "    FROM {{schema}}.Tickets AS t "
                + "    WHERE t.EventId = e.EventId "
                + "    ORDER BY t.SoldAt, t.TicketId "
                + ") AS x");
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
  "model": "Qwen3-Coder",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the input namespace BoxOffice is kept, so every class is in package BoxOffice (the 'package Shop;' in the brief read as the shape of the declaration, with the note to use the input namespace where it has one).",
    "Query classes are named after the input file and the query (FindTicketsSoldAt, FindMembersFromPilsen, ...), as the brief's 'one public class, named after the file' and 'MethodName.jpql' require; the input's '...Query' suffix was dropped because the class name must equal the file name. The method names are written in lowerCamelCase because the brief itself spells one of them findEventsWithGroupBookings; parameters keep the input names (soldAt).",
    "Mapped field names follow Java lowerCamelCase with getters/setters named after the input property names (getVenueId/setVenueId, getIsActive/setIsActive, getIsCancelled/setIsCancelled, ...), since a PascalCase field would not be a well-formed JavaBean property.",
    "Type mapping of the CLR types: int -> int, int? -> Integer, string -> String, bool -> boolean, decimal -> BigDecimal (precision 10, scale 2), DateTime -> java.time.Instant (the process, the server and the JDBC session are UTC; the columns are datetime / datetime2(0) without time zone). The single query parameter soldAt is therefore java.time.Instant.",
    "Projection queries return the raw jakarta.persistence.Query built with em.createQuery(jpql) / em.createNativeQuery(sql) as the brief prescribes; each result row is an Object[] whose elements are in the order of the source select list (TicketId, Seats / MemberId, FullName / VenueId, Events / EventId, Title / EventId, TicketId).",
    "FindLargestBookings is native SQL because JPQL has no TOP ... WITH TIES, and FindFirstSalePerEvent is native SQL because JPQL cannot express the CROSS APPLY with a TOP (1) ... ORDER BY lateral derived table; both are transcribed verbatim from the T-SQL with {{schema}} written in.",
    "FindMayEvents is also written as native SQL: the source compares a datetime2 column with the plain string literals '2025-05-01' and '2025-06-01', and a JPQL temporal comparison against string literals is not portable/deterministic; keeping the T-SQL guarantees the same rows. The literals are kept exactly as in the source.",
    "findEventsWithGroupBookings uses an ad-hoc HQL join (inner join Ticket t on t.eventId = e.eventId) since no associations are mapped, and no distinct is added: like the source it returns one Event per matching ticket row.",
    "count(*) in JPQL yields a Long while the T-SQL COUNT(*) yields an int; it is assumed the caller compares the projection values numerically (or as text) rather than by exact Java type.",
    "Column and table names are written explicitly (@Table schema = \"{{schema}}\") so that no naming strategy or default schema matters; no relationship, no @Temporal, no schema generation and no persistence unit configuration is added.",
    "The literal 'Plzeň' is kept as a real character in both the Java source and the .jpql file; it is assumed the caller compiles the sources as UTF-8 (the JDK 25 default).",
    "I did not search the web, open any link or repository, run code, or read or write any file; no tool, memory, project or external context was used - only this message and my own knowledge."
  ]
}
```