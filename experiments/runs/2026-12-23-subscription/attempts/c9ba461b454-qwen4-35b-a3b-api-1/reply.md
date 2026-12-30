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
    private int Capacity;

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

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int value) {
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
    private int Seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int value) {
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
        Query query = em.createQuery(
                "select t.TicketId, t.Seats from Ticket t where t.SoldAt = :soldAt");
        query.setParameter("soldAt", soldAt);
        return query;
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
                "select m.MemberId, m.FullName from Member m where m.City = 'Plzeň'");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
select m.MemberId, m.FullName from Member m where m.City = 'Plzeň'
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "select e from Event e, Ticket t where t.EventId = e.EventId and t.Seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select e from Event e, Ticket t where t.EventId = e.EventId and t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLargestBookingsQuery {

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

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDate;

public final class FindMayEventsQuery {

    public static Query findMayEvents(EntityManager em) {
        Query query = em.createQuery(
                "select e.EventId, e.Title from Event e "
                + "where e.StartsAt >= :startsFrom and e.StartsAt < :startsBefore");
        query.setParameter("startsFrom", LocalDate.of(2025, 5, 1).atStartOfDay());
        query.setParameter("startsBefore", LocalDate.of(2025, 6, 1).atStartOfDay());
        return query;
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
        return em.createQuery(
                "select e.VenueId, count(*) as Events from Event e "
                + "where e.IsCancelled = false group by e.VenueId");
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
select e.VenueId, count(*) as Events from Event e where e.IsCancelled = false group by e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindFirstSalePerEventQuery {

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.EventId, x.TicketId "
                + "FROM {{schema}}.Events AS e "
                + "CROSS APPLY ( "
                + "SELECT TOP (1) t.TicketId "
                + "FROM {{schema}}.Tickets AS t "
                + "WHERE t.EventId = e.EventId "
                + "ORDER BY t.SoldAt, t.TicketId "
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
  "model": "Claude (Anthropic), Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query method names are the source class names without the 'Query' suffix, first letter lower-cased (findTicketsSoldAt, findMembersFromPilsen, findEventsWithGroupBookings, findLargestBookings, findMayEvents, countOpenEventsByVenue, findFirstSalePerEvent), following the worked example; entity property names are kept as in the input, with getters/setters spelled with the first letter lower-cased as the example does.",
    "No association mappings are declared: the foreign keys (Events.VenueId, Tickets.EventId, Tickets.MemberId) are plain columns, since the source classes hold no navigation properties. Every table is in schema {{schema}}, written literally in each @Table and in every native SQL text.",
    "Type mapping: INT to Integer/int, NVARCHAR/CHAR to String, BIT to boolean, DECIMAL(10,2) to BigDecimal, DATETIME and DATETIME2(0) to LocalDateTime (a local date-time, no zone, as the source DateTime is). Ticket.MemberId is nullable, so Integer.",
    "findEventsWithGroupBookings keeps the source's inner join without DISTINCT, so an event with several qualifying tickets appears once per qualifying ticket, exactly as the source rows do. The join is written in the plain cross-join (theta) form 'from Event e, Ticket t where t.EventId = e.EventId' because the entities carry no association between them; it yields the same rows as the source's INNER JOIN ... ON.",
    "findLargestBookings (TOP (3) WITH TIES) and findFirstSalePerEvent (correlated CROSS APPLY with TOP (1) ... ORDER BY) have no JPQL equivalent, so they are written as native SQL through em.createNativeQuery(String) and returned untyped, giving one Object[] per row in the source select-list order.",
    "findMayEvents: JPQL has no date literal that Hibernate would compare to a date-time attribute, so the two bounds of the source's string literals '2025-05-01' and '2025-06-01' are bound as named parameters inside the method (startsFrom, startsBefore) to 2025-05-01T00:00 and 2025-06-01T00:00, i.e. the midnights T-SQL derives from those literals. The source method has no parameters, so the translated method has none either.",
    "In countOpenEventsByVenue, JPQL count(*) yields a Long while T-SQL COUNT(*) yields an int; the row and its order are the same, only the numeric wrapper class differs, which is assumed to be treated as an equal value by the comparison (the same kind of cross-language difference applies to DateTime versus LocalDateTime).",
    "findMembersFromPilsen keeps the city name as a string literal in the JPQL, as in the source; the column is NVARCHAR so the comparison with 'Plzeň' is unaffected by the driver's Unicode settings.",
    "findTicketsSoldAt binds its LocalDateTime parameter as a timestamp; SQL Server converts the DATETIME column to the higher-precedence parameter type losslessly, so the equality test selects the same rows as the source.",
    "The class name Event does not clash with any java.lang type, so it is used unchanged; nothing is enhanced, no persistence.xml is written, and no DDL is produced."
  ]
}
```