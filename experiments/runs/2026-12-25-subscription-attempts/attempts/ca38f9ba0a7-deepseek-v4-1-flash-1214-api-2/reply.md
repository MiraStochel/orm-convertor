FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "\"Venues\"", schema = "\"{{schema}}\"")
public class Venue {

    @Id
    @Column(name = "\"VenueId\"", nullable = false)
    private int VenueId;

    @Column(name = "\"Name\"", nullable = false, length = 100)
    private String Name;

    @Column(name = "\"City\"", nullable = false, length = 60)
    private String City;

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int venueId) {
        VenueId = venueId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        City = city;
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
@Table(name = "\"Members\"", schema = "\"{{schema}}\"")
public class Member {

    @Id
    @Column(name = "\"MemberId\"", nullable = false)
    private int MemberId;

    @Column(name = "\"FullName\"", nullable = false, length = 100)
    private String FullName;

    @Column(name = "\"City\"", nullable = true, length = 60)
    private String City;

    @Column(name = "\"Country\"", nullable = true, length = 2)
    private String Country;

    @Column(name = "\"JoinedAt\"", nullable = false)
    private LocalDateTime JoinedAt;

    @Column(name = "\"IsActive\"", nullable = false)
    private boolean IsActive;

    public int getMemberId() {
        return MemberId;
    }

    public void setMemberId(int memberId) {
        MemberId = memberId;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String fullName) {
        FullName = fullName;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        City = city;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        Country = country;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime joinedAt) {
        JoinedAt = joinedAt;
    }

    public boolean getIsActive() {
        return IsActive;
    }

    public boolean isActive() {
        return IsActive;
    }

    public void setIsActive(boolean isActive) {
        IsActive = isActive;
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
@Table(name = "\"Events\"", schema = "\"{{schema}}\"")
public class Event {

    @Id
    @Column(name = "\"EventId\"", nullable = false)
    private int EventId;

    @Column(name = "\"VenueId\"", nullable = false)
    private int VenueId;

    @Column(name = "\"Title\"", nullable = false, length = 200)
    private String Title;

    @Column(name = "\"StartsAt\"", nullable = false)
    private LocalDateTime StartsAt;

    @Column(name = "\"Capacity\"", nullable = false)
    private int Capacity;

    @Column(name = "\"IsCancelled\"", nullable = false)
    private boolean IsCancelled;

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int eventId) {
        EventId = eventId;
    }

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int venueId) {
        VenueId = venueId;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        Title = title;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime startsAt) {
        StartsAt = startsAt;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int capacity) {
        Capacity = capacity;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public boolean isCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        IsCancelled = isCancelled;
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
@Table(name = "\"Tickets\"", schema = "\"{{schema}}\"")
public class Ticket {

    @Id
    @Column(name = "\"TicketId\"", nullable = false)
    private int TicketId;

    @Column(name = "\"EventId\"", nullable = false)
    private int EventId;

    @Column(name = "\"MemberId\"", nullable = true)
    private Integer MemberId;

    @Column(name = "\"Seats\"", nullable = false)
    private int Seats;

    @Column(name = "\"Price\"", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    @Column(name = "\"SoldAt\"", nullable = false)
    private LocalDateTime SoldAt;

    public int getTicketId() {
        return TicketId;
    }

    public void setTicketId(int ticketId) {
        TicketId = ticketId;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int eventId) {
        EventId = eventId;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer memberId) {
        MemberId = memberId;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int seats) {
        Seats = seats;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        Price = price;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime soldAt) {
        SoldAt = soldAt;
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
        return em.createNativeQuery("""
                SELECT t.TicketId, t.Seats
                FROM [{{schema}}].[Tickets] AS t
                WHERE t.SoldAt = CAST(:soldAt AS datetime)
                """).setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM [{{schema}}].[Tickets] AS t
WHERE t.SoldAt = CAST(:soldAt AS datetime)
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        return em.createNativeQuery("""
                SELECT m.MemberId, m.FullName
                FROM [{{schema}}].[Members] AS m
                WHERE m.City = N'Plzeň'
                """);
    }
}
```

FILE: FindMembersFromPilsen.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM [{{schema}}].[Members] AS m
WHERE m.City = N'Plzeň'
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery("""
                SELECT e
                FROM Event e, Ticket t
                WHERE t.EventId = e.EventId
                  AND t.Seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
SELECT e
FROM Event e, Ticket t
WHERE t.EventId = e.EventId
  AND t.Seats >= 4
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

public class FindMayEventsQuery {

    public static Query FindMayEvents(EntityManager em) {
        return em.createNativeQuery("""
                SELECT e.EventId, e.Title
                FROM [{{schema}}].[Events] AS e
                WHERE e.StartsAt >= '2025-05-01'
                  AND e.StartsAt < '2025-06-01'
                """);
    }
}
```

FILE: FindMayEvents.sql | SqlQuery
```sql
SELECT e.EventId, e.Title
FROM [{{schema}}].[Events] AS e
WHERE e.StartsAt >= '2025-05-01'
  AND e.StartsAt < '2025-06-01'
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

public class FindFirstSalePerEventQuery {

    public static Query FindFirstSalePerEvent(EntityManager em) {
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
  "model": "OpenAI GPT (exact model version is not exposed by this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace BoxOffice is used as the Java package; Shop in the format description is treated as an illustrative placeholder.",
    "T-SQL-specific or type-sensitive queries use Hibernate native SQL so that TOP WITH TIES, CROSS APPLY, COUNT(*) integer results, Unicode literals, and SQL Server date/parameter conversion match the source queries. Native queries provide a SqlQuery file instead of a JpqlQuery file.",
    "The Dapper DateTime parameter is represented by java.time.LocalDateTime and explicitly cast to SQL Server datetime to reproduce Dapper's parameter conversion for equality against the DATETIME SoldAt column.",
    "C# decimal maps to java.math.BigDecimal, C# nullable int? maps to Integer, and SQL bit maps to Java boolean.",
    "Explicitly quoted table, schema, and column identifiers preserve the PascalCase names under Hibernate's default physical naming strategy."
  ]
}
```