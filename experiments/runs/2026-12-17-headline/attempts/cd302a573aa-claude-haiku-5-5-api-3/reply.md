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

    @Column(name = "Name")
    private String Name;

    @Column(name = "City")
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

    @Column(name = "FullName")
    private String FullName;

    @Column(name = "City")
    private String City;

    @Column(name = "Country")
    private String Country;

    @Column(name = "JoinedAt")
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive")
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

    @Column(name = "Title")
    private String Title;

    @Column(name = "StartsAt")
    private LocalDateTime StartsAt;

    @Column(name = "Capacity")
    private int Capacity;

    @Column(name = "IsCancelled")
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

    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "Seats")
    private int Seats;

    @Column(name = "Price")
    private BigDecimal Price;

    @Column(name = "SoldAt")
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
            FROM Ticket t
            WHERE t.SoldAt = :soldAt
            """;
        return em.createQuery(jpql).setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```jpql
SELECT t.TicketId, t.Seats
FROM Ticket t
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

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        String jpql = """
            SELECT e
            FROM Event e
            INNER JOIN Ticket t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
SELECT e
FROM Event e
INNER JOIN Ticket t ON t.EventId = e.EventId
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

    public static Query FindMayEvents(EntityManager em) {
        String jpql = """
            SELECT e.EventId, e.Title
            FROM Event e
            WHERE e.StartsAt >= :fromDate AND e.StartsAt < :toDate
            """;
        return em.createQuery(jpql)
                 .setParameter("fromDate", LocalDateTime.of(2025, 5, 1, 0, 0))
                 .setParameter("toDate", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
SELECT e.EventId, e.Title
FROM Event e
WHERE e.StartsAt >= :fromDate AND e.StartsAt < :toDate
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        String jpql = """
            SELECT e.VenueId, cast(count(e) as Integer)
            FROM Event e
            WHERE e.IsCancelled = false
            GROUP BY e.VenueId
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
SELECT e.VenueId, cast(count(e) as Integer)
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
            FROM {{schema}}.Events AS e
            CROSS APPLY (
                SELECT TOP (1) t.TicketId
                FROM {{schema}}.Tickets AS t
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input, not the example name Shop.",
    "The Venue table is named Venues; the input gives no table for Venue. Members, Events and Tickets are taken from the SQL of the queries.",
    "Column names equal the C# property names. Java field, getter and setter names keep the input's PascalCase, and the JPQL attribute names are the same.",
    "Entities use field access; the boolean getter for IsCancelled and IsActive is named getIsCancelled / getIsActive.",
    "Types: DateTime maps to LocalDateTime (datetime2 assumed), decimal to BigDecimal, bool to boolean (bit), int? to Integer.",
    "Entity name Member is used as a JPQL identifier in FROM Member AS m; assumed accepted by the Hibernate 7 HQL grammar.",
    "The literal '2025-05-01' and '2025-06-01' comparisons are replaced by LocalDateTime parameters set inside FindMayEvents, with the same instants.",
    "The literal N'Plzeň' is replaced by a bound parameter set to \"Plze\\u0148\" (precomposed ň, U+0148), so the value is sent as nvarchar.",
    "FindLargestBookings and FindFirstSalePerEvent use TOP ... WITH TIES and CROSS APPLY, which JPQL cannot express, so they are native SQL with a SqlQuery file each; no JpqlQuery file is written for native queries.",
    "COUNT is cast to Integer in CountOpenEventsByVenue so the count type matches SQL Server's int from Dapper.",
    "FindEventsWithGroupBookings returns one Event per qualifying ticket, as the SQL inner join does, since Hibernate does not remove duplicates without DISTINCT.",
    "Queries without parameters in the input take only the EntityManager; the literal values needed are set inside the method.",
    "The JPQL or SQL text is embedded in each Java query file as a text block and is identical to its .jpql or .sql file.",
    "Entities have no generated identifiers; the existing tables supply the key values.",
    "Nothing was run, compiled or checked against a database."
  ]
}
```