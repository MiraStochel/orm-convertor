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
    private Integer VenueId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "City", nullable = false)
    private String City;

    public Integer getVenueId() {
        return VenueId;
    }

    public void setVenueId(Integer value) {
        VenueId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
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
    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "FullName", nullable = false)
    private String FullName;

    @Column(name = "City")
    private String City;

    @Column(name = "Country")
    private String Country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer value) {
        MemberId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        FullName = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        Country = value;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime value) {
        JoinedAt = value;
    }

    public boolean isIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean value) {
        IsActive = value;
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
    @Column(name = "EventId")
    private Integer EventId;

    @Column(name = "VenueId", nullable = false)
    private Integer VenueId;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private Integer Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Integer getEventId() {
        return EventId;
    }

    public void setEventId(Integer value) {
        EventId = value;
    }

    public Integer getVenueId() {
        return VenueId;
    }

    public void setVenueId(Integer value) {
        VenueId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime value) {
        StartsAt = value;
    }

    public Integer getCapacity() {
        return Capacity;
    }

    public void setCapacity(Integer value) {
        Capacity = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        IsCancelled = value;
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
    @Column(name = "TicketId")
    private Integer TicketId;

    @Column(name = "EventId", nullable = false)
    private Integer EventId;

    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "Seats", nullable = false)
    private Integer Seats;

    @Column(name = "Price", nullable = false)
    private BigDecimal Price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime SoldAt;

    public Integer getTicketId() {
        return TicketId;
    }

    public void setTicketId(Integer value) {
        TicketId = value;
    }

    public Integer getEventId() {
        return EventId;
    }

    public void setEventId(Integer value) {
        EventId = value;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer value) {
        MemberId = value;
    }

    public Integer getSeats() {
        return Seats;
    }

    public void setSeats(Integer value) {
        Seats = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        Price = value;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime value) {
        SoldAt = value;
    }
}
```

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public final class FindTicketsSoldAtQuery {

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createQuery(
                "select t.TicketId, t.Seats from Ticket t where t.SoldAt = :soldAt")
                .setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```jpql
select t.TicketId, t.Seats from Ticket t where t.SoldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindMembersFromPilsenQuery {

    public static Query findMembersFromPilsen(EntityManager em) {
        return em.createQuery(
                "select m.MemberId, m.FullName from Member m where m.City = :city")
                .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
select m.MemberId, m.FullName from Member m where m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "select e from Event e join Ticket t on t.EventId = e.EventId where t.Seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select e from Event e join Ticket t on t.EventId = e.EventId where t.Seats >= 4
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
                FROM [{{schema}}].[Tickets] AS t
                ORDER BY t.Seats DESC
                """);
    }
}
```

FILE: FindLargestBookings.sql | SqlQuery
```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM [{{schema}}].[Tickets] AS t
ORDER BY t.Seats DESC
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public final class FindMayEventsQuery {

    public static Query findMayEvents(EntityManager em) {
        return em.createQuery(
                "select e.EventId, e.Title from Event e where e.StartsAt >= :startsFrom and e.StartsAt < :startsBefore")
                .setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("startsBefore", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.EventId, e.Title from Event e where e.StartsAt >= :startsFrom and e.StartsAt < :startsBefore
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
                FROM [{{schema}}].[Events] AS e
                WHERE e.IsCancelled = 0
                GROUP BY e.VenueId
                """);
    }
}
```

FILE: CountOpenEventsByVenue.sql | SqlQuery
```sql
SELECT e.VenueId, COUNT(*) AS Events
FROM [{{schema}}].[Events] AS e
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
                SELECT e.EventId, x.TicketId
                FROM [{{schema}}].[Events] AS e
                CROSS APPLY (
                    SELECT TOP (1) t.TicketId
                    FROM [{{schema}}].[Tickets] AS t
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
FROM [{{schema}}].[Events] AS e
CROSS APPLY (
    SELECT TOP (1) t.TicketId
    FROM [{{schema}}].[Tickets] AS t
    WHERE t.EventId = e.EventId
    ORDER BY t.SoldAt, t.TicketId
) AS x
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes Venue, Member, Event and Ticket map the four tables one to one, with package BoxOffice (the C# namespace). Keys are single @Id columns; no identity generation is declared because the tables are not identity-based in the input (Tickets, Events, Members and Venues have plain INT keys).",
    "Field and property names keep the C# PascalCase spelling, so JPQL uses e.g. t.TicketId, t.SoldAt; JPQL entity names are the class names (Venue, Member, Event, Ticket).",
    "C# int columns are mapped to Integer, nullable columns to reference types, bit columns to boolean, DATETIME and DATETIME2 to LocalDateTime, DECIMAL(10,2) to BigDecimal, and CHAR(2) Country to String (SQL Server returns the same padded string through getString as Dapper does).",
    "Member.City = N'Plzeň' cannot be written as a JPQL literal: Hibernate renders string literals as non-Unicode varchar, so the character ň (U+0148) would be converted to '?' under the Latin1 code page and the comparison would fail. The JPQL therefore uses the named parameter :city, and the method binds the value Plzeň (written as \\u0148 in Java) with setParameter, which goes out as nvarchar. This is an internal parameter, not a new method parameter.",
    "The date literals '2025-05-01' and '2025-06-01' in FindMayEvents are bound as LocalDateTime parameters :startsFrom and :startsBefore set inside the method, giving the same midnight boundaries the datetime2(0) comparison used.",
    "FindEventsWithGroupBookings keeps the SQL join semantics: no DISTINCT is written, so an event with several qualifying tickets appears once per ticket, as in the Dapper query. The explicit entity join uses an ON clause because Ticket and Event are not mapped with a relationship.",
    "TOP (3) WITH TIES in FindLargestBookings, CROSS APPLY with TOP (1) in FindFirstSalePerEvent, and the COUNT(*) grouping in CountOpenEventsByVenue are written as native SQL, because JPQL has no equivalents for TOP/WITH TIES or CROSS APPLY.",
    "CountOpenEventsByVenue is native SQL on purpose: JPQL COUNT returns Long, whereas the Dapper query returns an int, so the native query returns the same Integer values. IsCancelled = 0 is kept as the SQL bit comparison.",
    "The projection queries return Query and each row is an Object[] in select-list order; FindEventsWithGroupBookings returns TypedQuery<Event>.",
    "Native SQL and JPQL both refer to the schema through {{schema}} as the schema of each table, in the annotations and in the SQL texts.",
    "The entity name Member is a JPQL keyword (MEMBER OF) in the abstract grammar; I assumed Hibernate 7's HQL parser accepts it as an entity name in 'from Member m' and kept the class name as the entity name.",
    "The Java sources contain no configuration, persistence.xml or connection code; the Java files use only jakarta.persistence and java.time/java.math types from the JDK, and all imports are written in each file."
  ]
}
```