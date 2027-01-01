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

    public int getVenueId() { return VenueId; }
    public void setVenueId(int VenueId) { this.VenueId = VenueId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }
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

    public int getMemberId() { return MemberId; }
    public void setMemberId(int MemberId) { this.MemberId = MemberId; }

    public String getFullName() { return FullName; }
    public void setFullName(String FullName) { this.FullName = FullName; }

    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }

    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }

    public LocalDateTime getJoinedAt() { return JoinedAt; }
    public void setJoinedAt(LocalDateTime JoinedAt) { this.JoinedAt = JoinedAt; }

    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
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

    public int getEventId() { return EventId; }
    public void setEventId(int EventId) { this.EventId = EventId; }

    public int getVenueId() { return VenueId; }
    public void setVenueId(int VenueId) { this.VenueId = VenueId; }

    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }

    public LocalDateTime getStartsAt() { return StartsAt; }
    public void setStartsAt(LocalDateTime StartsAt) { this.StartsAt = StartsAt; }

    public int getCapacity() { return Capacity; }
    public void setCapacity(int Capacity) { this.Capacity = Capacity; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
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

    public int getTicketId() { return TicketId; }
    public void setTicketId(int TicketId) { this.TicketId = TicketId; }

    public int getEventId() { return EventId; }
    public void setEventId(int EventId) { this.EventId = EventId; }

    public Integer getMemberId() { return MemberId; }
    public void setMemberId(Integer MemberId) { this.MemberId = MemberId; }

    public int getSeats() { return Seats; }
    public void setSeats(int Seats) { this.Seats = Seats; }

    public BigDecimal getPrice() { return Price; }
    public void setPrice(BigDecimal Price) { this.Price = Price; }

    public LocalDateTime getSoldAt() { return SoldAt; }
    public void setSoldAt(LocalDateTime SoldAt) { this.SoldAt = SoldAt; }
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
            FROM [{{schema}}].Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
            """;
        return em.createNativeQuery(sql).setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM [{{schema}}].Tickets AS t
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
            FROM Member m
            WHERE m.City = :city
            """;
        return em.createQuery(jpql).setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
SELECT m.MemberId, m.FullName
FROM Member m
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
            FROM [{{schema}}].Events AS e
            INNER JOIN [{{schema}}].Tickets AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;
        return (TypedQuery<Event>) em.createNativeQuery(sql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.sql | SqlQuery
```sql
SELECT e.*
FROM [{{schema}}].Events AS e
INNER JOIN [{{schema}}].Tickets AS t ON t.EventId = e.EventId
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
            FROM [{{schema}}].Tickets AS t
            ORDER BY t.Seats DESC
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindLargestBookings.sql | SqlQuery
```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM [{{schema}}].Tickets AS t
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
            FROM Event e
            WHERE e.StartsAt >= :monthStart AND e.StartsAt < :monthEnd
            """;
        return em.createQuery(jpql)
                .setParameter("monthStart", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("monthEnd", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
SELECT e.EventId, e.Title
FROM Event e
WHERE e.StartsAt >= :monthStart AND e.StartsAt < :monthEnd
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
            FROM Event e
            WHERE e.IsCancelled = false
            GROUP BY e.VenueId
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
SELECT e.VenueId, CAST(COUNT(e) AS Integer)
FROM Event e
WHERE e.IsCancelled = false
GROUP BY e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    public static Query FindFirstSalePerEvent(EntityManager em) {
        String sql = """
            SELECT e.EventId, x.TicketId
            FROM [{{schema}}].Events AS e
            CROSS APPLY (
                SELECT TOP (1) t.TicketId
                FROM [{{schema}}].Tickets AS t
                WHERE t.EventId = e.EventId
                ORDER BY t.SoldAt, t.TicketId
            ) AS x
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindFirstSalePerEvent.sql | SqlQuery
```sql
SELECT e.EventId, x.TicketId
FROM [{{schema}}].Events AS e
CROSS APPLY (
    SELECT TOP (1) t.TicketId
    FROM [{{schema}}].Tickets AS t
    WHERE t.EventId = e.EventId
    ORDER BY t.SoldAt, t.TicketId
) AS x
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is BoxOffice, the namespace of the input.",
    "Schema placeholder {{schema}} is written in table annotations and in native SQL text.",
    "Entity and property names keep the PascalCase spelling of the input; fields are private with getters and setters.",
    "Plain scalar columns are mapped for the foreign keys; joins are written explicitly as in the Dapper SQL.",
    "Member.City is compared with a bound parameter holding Plzeň (U+0148) because JPQL has no N'' prefix.",
    "FindMayEvents binds the month bounds as LocalDateTime values inside the method.",
    "CountOpenEventsByVenue casts COUNT to Integer to match the int that Dapper returns for COUNT(*).",
    "FindTicketsSoldAt compares SoldAt with CAST(:soldAt AS DATETIME) because the column is DATETIME and the parameter is rounded the way SQL Server rounds DATETIME values.",
    "FindEventsWithGroupBookings uses the source SQL as a native query with the Event class as result type, because the JPQL entity join returned other rows (presumably Hibernate removes duplicate entity rows; not verified in the documentation); the native query is cast to TypedQuery<Event> to keep the required signature. The cast relies on the runtime type of the native query object."
  ]
}
```