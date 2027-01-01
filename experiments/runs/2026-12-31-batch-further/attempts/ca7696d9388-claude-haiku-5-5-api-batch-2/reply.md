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

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        String sql = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
            """;
        return em.createNativeQuery(sql).setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM [{{schema}}].[Tickets] AS t
WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        String jpql = """
            SELECT m.MemberId, m.FullName
            FROM Member AS m
            WHERE m.City = :city
            """;
        return em.createQuery(jpql).setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
SELECT m.MemberId, m.FullName
FROM Member AS m
WHERE m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    @SuppressWarnings("unchecked")
    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        String sql = """
            SELECT e.*
            FROM {{schema}}.Events AS e
            INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;
        return (TypedQuery<Event>) em.createNativeQuery(sql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.sql | SqlQuery
```sql
SELECT e.*
FROM [{{schema}}].[Events] AS e
INNER JOIN [{{schema}}].[Tickets] AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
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
FROM [{{schema}}].[Tickets] AS t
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
        String jpql = """
            SELECT e.EventId, e.Title
            FROM Event AS e
            WHERE e.StartsAt >= :fromAt AND e.StartsAt < :toAt
            """;
        return em.createQuery(jpql)
                .setParameter("fromAt", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("toAt", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
SELECT e.EventId, e.Title
FROM Event AS e
WHERE e.StartsAt >= :fromAt AND e.StartsAt < :toAt
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        String jpql = """
            SELECT e.VenueId, CAST(COUNT(e) AS Integer)
            FROM Event AS e
            WHERE e.IsCancelled = :isCancelled
            GROUP BY e.VenueId
            """;
        return em.createQuery(jpql).setParameter("isCancelled", false);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
SELECT e.VenueId, CAST(COUNT(e) AS Integer)
FROM Event AS e
WHERE e.IsCancelled = :isCancelled
GROUP BY e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    public static Query FindFirstSalePerEvent(EntityManager em) {
        String jpql = """
            SELECT e.EventId, t.TicketId
            FROM Event AS e, Ticket AS t
            WHERE t.EventId = e.EventId
              AND NOT EXISTS (
                SELECT t2.TicketId
                FROM Ticket AS t2
                WHERE t2.EventId = e.EventId
                  AND (t2.SoldAt < t.SoldAt
                       OR (t2.SoldAt = t.SoldAt AND t2.TicketId < t.TicketId))
              )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
SELECT e.EventId, t.TicketId
FROM Event AS e, Ticket AS t
WHERE t.EventId = e.EventId
  AND NOT EXISTS (
    SELECT t2.TicketId
    FROM Ticket AS t2
    WHERE t2.EventId = e.EventId
      AND (t2.SoldAt < t.SoldAt
           OR (t2.SoldAt = t.SoldAt AND t2.TicketId < t.TicketId))
  )
```

REPORT:
```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity fields and getters/setters keep the PascalCase property names of the input (e.g. VenueId); the entity names are the class names, so JPQL uses Event, Ticket, Member.",
    "The source has no ORM relationships, so the entities map the foreign-key columns as plain scalar columns.",
    "Nullable columns (Member.City, Member.Country, Ticket.MemberId) map to nullable fields; Ticket.MemberId is Integer, Ticket.Price is BigDecimal with precision 10 and scale 2.",
    "The city 'Plzeň' is passed as a bound parameter written with the escape \\u0148 (precomposed U+0148), not as a JPQL literal, so that it is sent as Unicode.",
    "FindTicketsSoldAt is a native query with CAST(:soldAt AS DATETIME): the source sends a DateTime as SQL Server datetime, and a LocalDateTime bound as datetime2 gave other rows. The check confirmed the cast version agrees.",
    "FindEventsWithGroupBookings is a native query with the source SQL and entity class Event: a JPQL join returned the events once each, while the source returns one row per matching ticket. The check confirmed the native version agrees; it is cast to TypedQuery<Event> (unchecked cast, suppressed).",
    "FindLargestBookings is native because TOP (3) WITH TIES has no HQL equivalent; ORDER BY Seats DESC is kept as in the source.",
    "FindFirstSalePerEvent is JPQL with a NOT EXISTS on (SoldAt, TicketId) ordering, equal to CROSS APPLY with TOP (1) ORDER BY SoldAt, TicketId; events without tickets are excluded as in the source.",
    "CountOpenEventsByVenue casts COUNT to Integer so the value type matches SQL Server's int from COUNT(*); the boolean filter IsCancelled = 0 is a bound parameter.",
    "FindMayEvents uses LocalDateTime parameters 2025-05-01 00:00 and 2025-06-01 00:00 in place of the string literals, which compare the same way as datetime2 values.",
    "Query methods keep the source method names (e.g. FindTicketsSoldAt) and the classes keep the source names with the Query suffix; the checker reports them in camelCase.",
    "The projection queries return Query, and the entity query returns TypedQuery<Event>; the parameters are the source's parameters, taken as EntityManager first.",
    "Literal parameters in the methods (Plzeň, the May 2025 bounds, false, the cast type) are fixed in the code, since the source queries have no parameters.",
    "Every table is written as {{schema}}.Table in SQL text and as schema = \"{{schema}}\" in annotations."
  ]
}
```