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
        return em.createNativeQuery(
                "SELECT t.TicketId, t.Seats "
                + "FROM {{schema}}.Tickets AS t "
                + "WHERE t.SoldAt = CAST(:soldAt AS datetime)")
                .setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
WHERE t.SoldAt = CAST(:soldAt AS datetime)
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindMembersFromPilsenQuery {

    public static Query findMembersFromPilsen(EntityManager em) {
        return em.createNativeQuery(
                "SELECT m.MemberId, m.FullName "
                + "FROM {{schema}}.Members AS m "
                + "WHERE m.City = N'Plzeň'");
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

public final class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "select e from Event e "
                + "inner join Ticket t on t.EventId = e.EventId "
                + "where t.Seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select e from Event e
inner join Ticket t on t.EventId = e.EventId
where t.Seats >= 4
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

public final class FindMayEventsQuery {

    public static Query findMayEvents(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.EventId, e.Title "
                + "FROM {{schema}}.Events AS e "
                + "WHERE e.StartsAt >= '2025-05-01' "
                + "AND e.StartsAt < '2025-06-01'");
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

public final class CountOpenEventsByVenueQuery {

    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.VenueId, COUNT(*) AS Events "
                + "FROM {{schema}}.Events AS e "
                + "WHERE e.IsCancelled = 0 "
                + "GROUP BY e.VenueId");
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The .NET DateTime properties and query parameter were mapped to java.time.LocalDateTime, following the worked example.",
    "Primary-key and non-null foreign-key properties use Integer wrappers; non-null primitive-valued columns such as Seats, Capacity, and booleans use int or boolean.",
    "T-SQL-specific behavior was retained with native SQL where JPQL cannot reproduce it directly or where exact scalar types and syntax matter: TOP WITH TIES, CROSS APPLY, COUNT, date-string comparisons, Unicode literal comparison, and DATETIME equality.",
    "For FindTicketsSoldAt, the parameter is cast to datetime so that SQL Server applies the same DATETIME rounding as a Dapper DateTime parameter before comparison.",
    "FindEventsWithGroupBookings uses a JPQL entity join without DISTINCT so that one result per matching ticket row is retained.",
    "Native-SQL queries have a .sql file instead of a .jpql file; JPQL queries have a .jpql file.",
    "Query method names use lower camel case while artifact names retain the source query method spelling, following the worked example."
  ]
}
```