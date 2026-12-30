FILE: Venue.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "`Venues`", schema = "{{schema}}")
public class Venue {

    @Id
    @Column(name = "`VenueId`")
    private int VenueId;

    @Column(name = "`Name`")
    private String Name;

    @Column(name = "`City`")
    private String City;

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int venueId) {
        this.VenueId = venueId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }
}
```

FILE: Member.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "`Members`", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "`MemberId`")
    private int MemberId;

    @Column(name = "`FullName`")
    private String FullName;

    @Column(name = "`City`")
    private String City;

    @Column(name = "`Country`")
    private String Country;

    @Column(name = "`JoinedAt`")
    private LocalDateTime JoinedAt;

    @Column(name = "`IsActive`")
    private boolean IsActive;

    public int getMemberId() {
        return MemberId;
    }

    public void setMemberId(int memberId) {
        this.MemberId = memberId;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String fullName) {
        this.FullName = fullName;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        this.Country = country;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime joinedAt) {
        this.JoinedAt = joinedAt;
    }

    public boolean getIsActive() {
        return IsActive;
    }

    public boolean isActive() {
        return IsActive;
    }

    public void setIsActive(boolean isActive) {
        this.IsActive = isActive;
    }
}
```

FILE: Event.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "`Events`", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "`EventId`")
    private int EventId;

    @Column(name = "`VenueId`")
    private int VenueId;

    @Column(name = "`Title`")
    private String Title;

    @Column(name = "`StartsAt`")
    private LocalDateTime StartsAt;

    @Column(name = "`Capacity`")
    private int Capacity;

    @Column(name = "`IsCancelled`")
    private boolean IsCancelled;

    public Event() {
    }

    public Event(int eventId, int venueId, String title, LocalDateTime startsAt, int capacity, boolean isCancelled) {
        this.EventId = eventId;
        this.VenueId = venueId;
        this.Title = title;
        this.StartsAt = startsAt;
        this.Capacity = capacity;
        this.IsCancelled = isCancelled;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int eventId) {
        this.EventId = eventId;
    }

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int venueId) {
        this.VenueId = venueId;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        this.Title = title;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime startsAt) {
        this.StartsAt = startsAt;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int capacity) {
        this.Capacity = capacity;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public boolean isCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
    }
}
```

FILE: Ticket.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "`Tickets`", schema = "{{schema}}")
public class Ticket {

    @Id
    @Column(name = "`TicketId`")
    private int TicketId;

    @Column(name = "`EventId`")
    private int EventId;

    @Column(name = "`MemberId`")
    private Integer MemberId;

    @Column(name = "`Seats`")
    private int Seats;

    @Column(name = "`Price`", precision = 10, scale = 2)
    private BigDecimal Price;

    @Column(name = "`SoldAt`")
    private LocalDateTime SoldAt;

    public int getTicketId() {
        return TicketId;
    }

    public void setTicketId(int ticketId) {
        this.TicketId = ticketId;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int eventId) {
        this.EventId = eventId;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer memberId) {
        this.MemberId = memberId;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int seats) {
        this.Seats = seats;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        this.Price = price;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime soldAt) {
        this.SoldAt = soldAt;
    }
}
```

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAtQuery {

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        Query query = em.createNativeQuery("""
                SELECT t.TicketId, t.Seats
                FROM {{schema}}.Tickets AS t
                WHERE t.SoldAt = CAST(:soldAt AS datetime)
                """);
        query.setParameter("soldAt", soldAt);
        return query;
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```jpql
SELECT t.TicketId, t.Seats
FROM Ticket t
WHERE t.SoldAt = :soldAt
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
WHERE t.SoldAt = CAST(:soldAt AS datetime)
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        return em.createNativeQuery("""
                SELECT m.MemberId, m.FullName
                FROM {{schema}}.Members AS m
                WHERE m.City = N'Plzeň'
                """);
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
SELECT m.MemberId, m.FullName
FROM Member m
WHERE m.City = 'Plzeň'
```

FILE: FindMembersFromPilsen.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM {{schema}}.Members AS m
WHERE m.City = N'Plzeň'
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery("""
                SELECT new Shop.Event(
                    e.EventId,
                    e.VenueId,
                    e.Title,
                    e.StartsAt,
                    e.Capacity,
                    e.IsCancelled
                )
                FROM Event e, Ticket t
                WHERE t.EventId = e.EventId
                  AND t.Seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
SELECT new Shop.Event(
    e.EventId,
    e.VenueId,
    e.Title,
    e.StartsAt,
    e.Capacity,
    e.IsCancelled
)
FROM Event e, Ticket t
WHERE t.EventId = e.EventId
  AND t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package Shop;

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

FILE: FindLargestBookings.jpql | JpqlQuery
```jpql
SELECT t.TicketId, t.Seats
FROM Ticket t
WHERE (
    SELECT COUNT(t2)
    FROM Ticket t2
    WHERE t2.Seats > t.Seats
) < 3
ORDER BY t.Seats DESC
```

FILE: FindLargestBookings.sql | SqlQuery
```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
ORDER BY t.Seats DESC
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEventsQuery {

    public static Query FindMayEvents(EntityManager em) {
        return em.createNativeQuery("""
                SELECT e.EventId, e.Title
                FROM {{schema}}.Events AS e
                WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
                """);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
SELECT e.EventId, e.Title
FROM Event e
WHERE e.StartsAt >= {ts '2025-05-01 00:00:00'}
  AND e.StartsAt < {ts '2025-06-01 00:00:00'}
```

FILE: FindMayEvents.sql | SqlQuery
```sql
SELECT e.EventId, e.Title
FROM {{schema}}.Events AS e
WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package Shop;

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

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
SELECT e.VenueId, COUNT(e)
FROM Event e
WHERE e.IsCancelled = false
GROUP BY e.VenueId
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
package Shop;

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

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
SELECT e.EventId, t.TicketId
FROM Event e, Ticket t
WHERE t.EventId = e.EventId
  AND t.SoldAt = (
      SELECT MIN(t2.SoldAt)
      FROM Ticket t2
      WHERE t2.EventId = e.EventId
  )
  AND t.TicketId = (
      SELECT MIN(t3.TicketId)
      FROM Ticket t3
      WHERE t3.EventId = e.EventId
        AND t3.SoldAt = t.SoldAt
  )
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
  "model": "Anthropic Claude (exact version not provided in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Used package Shop as instructed, despite the input namespace being BoxOffice.",
    "Preserved the input property names in the entity fields and used field access, so JPQL path expressions use those exact names.",
    "Quoted explicit table and column identifiers with Hibernate backticks so the default physical naming strategy cannot rename columns such as EventId.",
    "Mapped SQL Server DATETIME and DATETIME2 columns to java.time.LocalDateTime, DECIMAL to java.math.BigDecimal, BIT to boolean, and nullable INT to Integer.",
    "Used native SQL where SQL Server-specific syntax, literal conversion, Unicode literals, exact COUNT behavior, TOP WITH TIES, or CROSS APPLY is needed; an equivalent JPQL file is also supplied for every native query.",
    "Dapper sends a DateTime parameter as SQL Server datetime, so the native equality predicate casts the bound LocalDateTime parameter to datetime to preserve the source query's rounding behavior.",
    "For FindEventsWithGroupBookings, used a constructor expression that creates an Event instance for each matching Event-Ticket row, preserving the duplicate rows produced by the source query instead of allowing Hibernate to deduplicate entity selections.",
    "Left the schema placeholder unquoted in schema attributes and native SQL."
  ]
}
```