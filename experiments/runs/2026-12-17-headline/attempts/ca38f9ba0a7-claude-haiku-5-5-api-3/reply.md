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

    @Column(name = "City", length = 60)
    private String City;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "Country", length = 2)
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

    @Column(name = "MemberId")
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

FILE: FindTicketsSoldAt.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAt {

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createQuery("""
            SELECT t.TicketId, t.Seats
            FROM Ticket AS t
            WHERE t.SoldAt = :soldAt
            """)
            .setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```jpql
SELECT t.TicketId, t.Seats
FROM Ticket AS t
WHERE t.SoldAt = :soldAt
```

FILE: FindMembersFromPilsen.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsen {

    public static Query FindMembersFromPilsen(EntityManager em) {
        return em.createNativeQuery("""
            SELECT m.MemberId, m.FullName
            FROM {{schema}}.Members AS m
            WHERE m.City = N'Plze\u0148'
            """);
    }
}
```

FILE: FindMembersFromPilsen.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM {{schema}}.Members AS m
WHERE m.City = N'Plzeň'
```

FILE: FindEventsWithGroupBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookings {

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery("""
            SELECT e
            FROM Event AS e
            JOIN Ticket AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
SELECT e
FROM Event AS e
JOIN Ticket AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
```

FILE: FindLargestBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookings {

    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery("""
            SELECT TOP (3) WITH TIES t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            ORDER BY t.Seats DESC
            """);
    }
}
```

FILE: FindLargestBookings.sql | SqlQuery
```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
ORDER BY t.Seats DESC
```

FILE: FindMayEvents.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindMayEvents {

    public static Query FindMayEvents(EntityManager em) {
        return em.createQuery("""
            SELECT e.EventId, e.Title
            FROM Event AS e
            WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsBefore
            """)
            .setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0))
            .setParameter("startsBefore", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
SELECT e.EventId, e.Title
FROM Event AS e
WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsBefore
```

FILE: CountOpenEventsByVenue.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenue {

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

FILE: CountOpenEventsByVenue.sql | SqlQuery
```sql
SELECT e.VenueId, COUNT(*) AS Events
FROM {{schema}}.Events AS e
WHERE e.IsCancelled = 0
GROUP BY e.VenueId
```

FILE: FindFirstSalePerEvent.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEvent {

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
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input, rather than the example name Shop.",
    "Property names are kept as in the input (PascalCase), used as field names, with getters and setters named after them.",
    "Entities are mapped with field access and plain scalar columns; the foreign-key columns (VenueId, EventId, MemberId) are ints, with no relationship mappings, as in the Dapper input.",
    "The schema is written as the schema attribute of @Table, and as {{schema}} in every SQL text.",
    "DATETIME and DATETIME2 map to LocalDateTime, DECIMAL(10,2) to BigDecimal, CHAR(2) to String with JdbcTypeCode CHAR, and BIT to boolean. No DDL is generated or validated.",
    "FindEventsWithGroupBookings is JPQL with an entity join using ON; like the Dapper query it returns one Event per matching ticket row, so duplicates are kept. Hibernate does not remove them without DISTINCT.",
    "FindTicketsSoldAt is JPQL with a LocalDateTime parameter. Hibernate binds it as datetime2 and SQL Server compares it with DATETIME, so equality depends on the parameter value matching the stored value at DATETIME precision.",
    "FindMayEvents has no source parameters, so its date bounds 2025-05-01 and 2025-06-01 are LocalDateTime constants set inside the method.",
    "FindMembersFromPilsen is native SQL so that the N'...' literal is sent unchanged; the Java source writes the letter ň as the escape \\u0148 so the file does not depend on the source encoding.",
    "FindLargestBookings (TOP (3) WITH TIES) and FindFirstSalePerEvent (CROSS APPLY with TOP (1)) cannot be expressed in JPQL and are native SQL.",
    "CountOpenEventsByVenue is native SQL so that COUNT(*) returns an int as in Dapper; JPQL COUNT would return a Long.",
    "Each query method name is the same as its class name, which Java allows. Row order is not guaranteed by any of the queries, so the caller should compare the rows as multisets.",
    "The entity names in JPQL are the default class names (Venue, Member, Event, Ticket)."
  ]
}
```