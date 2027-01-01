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
    private int VenueId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "City", nullable = false, length = 60)
    private String City;

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int VenueId) {
        this.VenueId = VenueId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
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
    private int MemberId;

    @Column(name = "FullName", nullable = false, length = 100)
    private String FullName;

    @Column(name = "City", nullable = true, length = 60)
    private String City;

    @Column(name = "Country", nullable = true, length = 2)
    private String Country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public int getMemberId() {
        return MemberId;
    }

    public void setMemberId(int MemberId) {
        this.MemberId = MemberId;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String FullName) {
        this.FullName = FullName;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime JoinedAt) {
        this.JoinedAt = JoinedAt;
    }

    public boolean getIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean IsActive) {
        this.IsActive = IsActive;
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
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Column(name = "Title", nullable = false, length = 200)
    private String Title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int EventId) {
        this.EventId = EventId;
    }

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int VenueId) {
        this.VenueId = VenueId;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime StartsAt) {
        this.StartsAt = StartsAt;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int Capacity) {
        this.Capacity = Capacity;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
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
    private int TicketId;

    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "MemberId", nullable = true)
    private Integer MemberId;

    @Column(name = "Seats", nullable = false)
    private int Seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime SoldAt;

    public int getTicketId() {
        return TicketId;
    }

    public void setTicketId(int TicketId) {
        this.TicketId = TicketId;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int EventId) {
        this.EventId = EventId;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer MemberId) {
        this.MemberId = MemberId;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int Seats) {
        this.Seats = Seats;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal Price) {
        this.Price = Price;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime SoldAt) {
        this.SoldAt = SoldAt;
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

    private static final String JPQL =
        "select t.TicketId, t.Seats from Ticket t where t.SoldAt = :soldAt";

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createQuery(JPQL)
            .setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```
select t.TicketId, t.Seats from Ticket t where t.SoldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    private static final String JPQL =
        "select m.MemberId, m.FullName from Member m where m.City = :city";

    public static Query FindMembersFromPilsen(EntityManager em) {
        // N'Plzeň': the literal is bound as a Unicode parameter, because an inline
        // literal would be sent as non-nationalized text and 'ň' is not in the CP1252 code page.
        return em.createQuery(JPQL)
            .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
select m.MemberId, m.FullName from Member m where m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    private static final String JPQL =
        "select e from Event e join Ticket t on t.EventId = e.EventId where t.Seats >= 4";

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(JPQL, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e from Event e join Ticket t on t.EventId = e.EventId where t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    private static final String SQL = """
        SELECT TOP (3) WITH TIES t.TicketId, t.Seats
        FROM {{schema}}.Tickets AS t
        ORDER BY t.Seats DESC
        """;

    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery(SQL);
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

    private static final String JPQL =
        "select e.EventId, e.Title from Event e " +
        "where e.StartsAt >= :fromInclusive and e.StartsAt < :toExclusive";

    public static Query FindMayEvents(EntityManager em) {
        return em.createQuery(JPQL)
            .setParameter("fromInclusive", LocalDateTime.of(2025, 5, 1, 0, 0))
            .setParameter("toExclusive", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
select e.EventId, e.Title from Event e where e.StartsAt >= :fromInclusive and e.StartsAt < :toExclusive
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    private static final String JPQL =
        "select e.VenueId, cast(count(e) as Integer) from Event e " +
        "where e.IsCancelled = :isCancelled group by e.VenueId";

    public static Query CountOpenEventsByVenue(EntityManager em) {
        return em.createQuery(JPQL)
            .setParameter("isCancelled", false);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
select e.VenueId, cast(count(e) as Integer) from Event e where e.IsCancelled = :isCancelled group by e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    private static final String SQL = """
        SELECT e.EventId, x.TicketId
        FROM {{schema}}.Events AS e
        CROSS APPLY (
            SELECT TOP (1) t.TicketId
            FROM {{schema}}.Tickets AS t
            WHERE t.EventId = e.EventId
            ORDER BY t.SoldAt, t.TicketId
        ) AS x
        """;

    public static Query FindFirstSalePerEvent(EntityManager em) {
        return em.createNativeQuery(SQL);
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
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input, not the Shop example in the rules.",
    "Entity field names and the getter/setter names keep the PascalCase property names of the input (for example getVenueId, getIsActive); boolean getters are named getIsActive/getIsCancelled to match the field names.",
    "Foreign-key columns (EventId, VenueId, MemberId) are mapped as plain scalar columns, not as associations, so the queries keep the exact join conditions of the source.",
    "Nullable columns are mapped with Integer and String; NOT NULL int and bit columns are mapped with int and boolean.",
    "Member is used as a JPQL entity name; I assume the Hibernate 7 HQL grammar accepts MEMBER as an identifier in FROM and in paths.",
    "The Plzeň literal is not written inline in JPQL: it is bound as the parameter city with the Java string Plze\\u0148, because Hibernate renders inline string literals without N prefix and 'ň' cannot be represented in the CP1252 code page of the database collation. The method sets the parameter itself, so its signature takes only the entity manager, as the source method does.",
    "The date range of FindMayEvents is set as LocalDateTime parameters 2025-05-01T00:00 (inclusive) and 2025-06-01T00:00 (exclusive), which give the same rows as the source string comparison with DATETIME2(0) under DATEFORMAT mdy and ISO dates.",
    "The boolean condition e.IsCancelled = 0 is written with a bound parameter isCancelled = false, to avoid depending on how Hibernate renders boolean literals for SQL Server.",
    "COUNT(*) in the source returns int; the JPQL uses cast(count(e) as Integer) so that the value type matches the int of the source.",
    "FindEventsWithGroupBookings keeps duplicate rows (one per qualifying ticket), as the source INNER JOIN does; no DISTINCT is added. Hibernate 6 and later do not add DISTINCT automatically.",
    "TOP (3) WITH TIES and CROSS APPLY have no JPQL equivalent, so FindLargestBookings and FindFirstSalePerEvent are written as native SQL with the same text as the source, using the {{schema}} placeholder.",
    "Ties in FindLargestBookings are returned in an order that SQL Server does not guarantee, as in the source; no tie-breaker is added.",
    "Comparison of DATETIME values in FindTicketsSoldAt: the LocalDateTime parameter is sent with its full precision, while Dapper's DateTime parameter may be rounded to the DATETIME precision of 1/300 second. The results match if the caller passes values with millisecond precision.",
    "Projection rows are returned as Object[] with the element types the driver and Hibernate produce: INT as Integer, NVARCHAR as String, DATETIME as java.sql.Timestamp in native queries and LocalDateTime in JPQL, DECIMAL as BigDecimal.",
    "The JPQL text is embedded in each Java query class and also given in the .jpql file; the native SQL is embedded in each Java class and also given in the .sql file.",
    "The schema placeholder {{schema}} is written unbracketed in native SQL (for example {{schema}}.Tickets), as in the source, and in the @Table schema attribute."
  ]
}
```