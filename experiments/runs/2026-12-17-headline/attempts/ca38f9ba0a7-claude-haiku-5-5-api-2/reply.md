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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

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

    @JdbcTypeCode(SqlTypes.CHAR)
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
        String jpql = """
            SELECT t.TicketId, t.Seats
            FROM Ticket AS t
            WHERE t.SoldAt = :soldAt
            """;
        return em.createQuery(jpql).setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```text
SELECT t.TicketId, t.Seats
FROM Ticket AS t
WHERE t.SoldAt = :soldAt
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
```text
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

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        String jpql = """
            SELECT e
            FROM Event AS e, Ticket AS t
            WHERE t.EventId = e.EventId AND t.Seats >= 4
            """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```text
SELECT e
FROM Event AS e, Ticket AS t
WHERE t.EventId = e.EventId AND t.Seats >= 4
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
            FROM [{{schema}}].[Tickets] AS t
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
            WHERE e.StartsAt >= :fromDate AND e.StartsAt < :toDate
            """;
        return em.createQuery(jpql)
                .setParameter("fromDate", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("toDate", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```text
SELECT e.EventId, e.Title
FROM Event AS e
WHERE e.StartsAt >= :fromDate AND e.StartsAt < :toDate
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        String sql = """
            SELECT e.VenueId, COUNT(*) AS Events
            FROM [{{schema}}].[Events] AS e
            WHERE e.IsCancelled = 0
            GROUP BY e.VenueId
            """;
        return em.createNativeQuery(sql);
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
        String sql = """
            SELECT e.EventId, x.TicketId
            FROM [{{schema}}].[Events] AS e
            CROSS APPLY (
                SELECT TOP (1) t.TicketId
                FROM [{{schema}}].[Tickets] AS t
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
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input, not the example name Shop.",
    "Entity field and property names keep the input's PascalCase spelling; annotations are on fields (field access), with a getter and setter for each field.",
    "Each query file is named after the source query class (for example FindTicketsSoldAtQuery.java), and its public static method takes the source method name (FindTicketsSoldAt).",
    "Queries that Hibernate can express in JPQL are JPQL; queries that need T-SQL features are native SQL: FindLargestBookings (TOP (3) WITH TIES), CountOpenEventsByVenue (COUNT(*) returns int, as Dapper does, where JPQL would return Long), and FindFirstSalePerEvent (CROSS APPLY with TOP). Native queries have a JavaQuery file and a SqlQuery file, and no JpqlQuery file.",
    "The Dapper method parameters are passed as method parameters: soldAt is a LocalDateTime. The source literals are bound as parameters set inside the method, because they are not parameters of the source methods: the city 'Plzeň' is bound as a Java String (written with a Unicode escape) to match the source's N'Plzeň' literal, and the two May 2025 dates are LocalDateTime values from 2025-05-01 00:00 to 2025-06-01 00:00.",
    "FindEventsWithGroupBookings uses a theta join on the basic EventId columns, not relationship mappings, so it keeps the source's one row per matching ticket, duplicates included, as Dapper does.",
    "DATETIME columns map to LocalDateTime. Ticket SoldAt equality depends on the caller passing values that match stored DATETIME values, as the source does.",
    "Country is CHAR(2) and is mapped with the CHAR JDBC type code; the other columns use Hibernate's default mapping of their Java types.",
    "Entity names are the class names (Venue, Member, Event, Ticket), and the tables already exist, so no schema generation or validation is configured.",
    "The entity classes have no explicit constructor, so the implicit public no-argument constructor serves Hibernate.",
    "Result rows of projection queries are Object[] values in the select-list order, and their element types follow the column types, as in Dapper."
  ]
}
```