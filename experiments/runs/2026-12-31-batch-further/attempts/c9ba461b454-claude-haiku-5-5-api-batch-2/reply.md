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

    @Column(name = "Country", length = 2)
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
        Query query = em.createQuery(
                "select m.MemberId, m.FullName from Member m where m.City = :city");
        query.setParameter("city", "Plze\u0148");
        return query;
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
        Query query = em.createQuery(
                "select e.EventId, e.Title from Event e where e.StartsAt >= :startFrom and e.StartsAt < :startTo");
        query.setParameter("startFrom", LocalDateTime.of(2025, 5, 1, 0, 0));
        query.setParameter("startTo", LocalDateTime.of(2025, 6, 1, 0, 0));
        return query;
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.EventId, e.Title from Event e where e.StartsAt >= :startFrom and e.StartsAt < :startTo
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class CountOpenEventsByVenueQuery {

    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createQuery(
                "select e.VenueId, cast(count(e) as Integer) as Events from Event e where e.IsCancelled = false group by e.VenueId");
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
select e.VenueId, cast(count(e) as Integer) as Events from Event e where e.IsCancelled = false group by e.VenueId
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
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table] in SQL text and as schema = \"{{schema}}\" in @Table annotations.",
    "Every input class is translated, including Venue, although no query uses it. Entity classes keep the input's PascalCase property names as Java field names, following the worked example; getters and setters follow the example's naming (isIsActive, isIsCancelled, isIsAborted-style for booleans).",
    "DateTime maps to java.time.LocalDateTime; decimal maps to java.math.BigDecimal; int? and int map to Integer and int; bit maps to boolean; CHAR(2) Country maps to String with length 2.",
    "Ids and foreign-key columns are Integer; non-null non-key ints are int. Ticket.Price is BigDecimal with precision 10 and scale 2. No relationships are mapped; all columns are plain.",
    "Entities are not generated: the tables have no IDENTITY columns in the input except none, so no @GeneratedValue is used. Entity names equal class names and JPQL uses them.",
    "FindTicketsSoldAt takes a LocalDateTime parameter soldAt, bound as the JPQL parameter :soldAt.",
    "FindMembersFromPilsen: the N'Plzeň' literal cannot be written as a JPQL literal that keeps its national prefix, and a non-N literal would lose the character ň under the code page of the database. The value is therefore bound as a String parameter named city (the driver sends String parameters as Unicode by default), with the value written as the escape \\u0148 in the Java source. The source query has no parameters, so the method takes only the entity manager and sets this one internally.",
    "FindEventsWithGroupBookings uses an entity join with an ON clause. Like the Dapper query, one row is returned per qualifying ticket, so an event with several qualifying tickets appears several times; no DISTINCT is added.",
    "FindLargestBookings uses SELECT TOP (3) WITH TIES, which JPQL cannot express, so it is a native query returning Object[] rows; its SQL is also given as a SqlQuery file.",
    "FindFirstSalePerEvent uses CROSS APPLY, which JPQL cannot express, so it is a native query returning Object[] rows; its SQL is also given as a SqlQuery file.",
    "FindMayEvents: the string literals '2025-05-01' and '2025-06-01' compared with a DATETIME2 column are implicitly converted to midnight datetime2 values, so they are replaced by LocalDateTime parameters startFrom and startTo with the same values. JPQL parameters are used because Hibernate 6 rejects comparing a LocalDateTime attribute with a String literal.",
    "CountOpenEventsByVenue: COUNT(*) returns int in SQL Server, so count(e) is wrapped in cast(... as Integer) to return Integer values as the Dapper query does. The boolean condition IsCancelled = 0 is written as = false, which the SQL Server dialect renders as 0.",
    "Query methods return Query for projections (rows as Object[]) and TypedQuery<Event> for the entity query, following the instructions of the task. Java method names are camelCase versions of the input method names, as in the worked example.",
    "The Java query classes contain the JPQL or SQL inline; the JpqlQuery and SqlQuery files carry the same text for reference.",
    "Hibernate's string-to-SQL binding for the Pilsen parameter relies on the Microsoft JDBC driver sending String parameters as nvarchar, which is the default (sendStringParametersAsUnicode = true)."
  ]
}
```