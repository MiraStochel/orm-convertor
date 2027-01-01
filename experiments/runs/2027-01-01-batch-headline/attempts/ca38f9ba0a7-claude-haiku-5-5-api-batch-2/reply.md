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

    @Column(name = "City", length = 60)
    private String City;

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
```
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
            FROM Member m
            WHERE m.City = :city
            """;
        return em.createQuery(jpql).setParameter("city", "Pl\u0148en");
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

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        String jpql = """
            SELECT e
            FROM Event e
            JOIN Ticket t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
SELECT e
FROM Event e
JOIN Ticket t ON t.EventId = e.EventId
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
            WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsBefore
            """;
        return em.createQuery(jpql)
                .setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("startsBefore", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
SELECT e.EventId, e.Title
FROM Event e
WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsBefore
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
            FROM {{schema}}.Events AS e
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
FROM {{schema}}.Events AS e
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
  "model": "Claude (Anthropic), exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input, not the example name Shop.",
    "Class names are kept, so the query classes keep the Query suffix (FindTicketsSoldAtQuery etc.) and each file is named after its class. JPQL and SQL files are named after the method.",
    "Property names are kept as in the input (VenueId, IsCancelled, ...) and used as Java field names with field access; boolean getters are named getIsActive/getIsCancelled to follow the input property names.",
    "DateTime maps to java.time.LocalDateTime; decimal maps to BigDecimal; int? maps to Integer; bit maps to boolean; CHAR(2) maps to String.",
    "Entities map the foreign-key columns as plain scalar columns, without associations, so that the mapped rows and the queries match the SQL exactly. Venue and Member are mapped even though no query uses Venue.",
    "FindTicketsSoldAt, FindMembersFromPilsen, FindEventsWithGroupBookings and FindMayEvents are written in JPQL. The JPQL uses the entity names Event, Ticket, Member and the attribute names of the input.",
    "FindEventsWithGroupBookings returns TypedQuery<Event> without DISTINCT, so an event appears once per matching ticket, as in the Dapper query which also has no DISTINCT.",
    "FindLargestBookings (TOP (3) WITH TIES) and FindFirstSalePerEvent (CROSS APPLY with TOP (1)) cannot be expressed in JPQL and are native SQL.",
    "CountOpenEventsByVenue is native SQL. A JPQL COUNT returns Long, while Dapper returns the SQL Server int, so the native query keeps the Integer type of the result values.",
    "The city Plzeň is passed as a String parameter (city) instead of the N'Plzeň' literal, so that the value is sent as a Unicode string; the character is written as the escape \\u0148 in the Java source.",
    "The date range of FindMayEvents is passed as LocalDateTime parameters startsFrom and startsBefore with the values 2025-05-01 00:00 and 2025-06-01 00:00, which are the same bounds as the string literals of the source.",
    "The source has no parameters for FindMayEvents and FindMembersFromPilsen, so the parameter names of the JPQL (startsFrom, startsBefore, city) are new names chosen by me and set inside the method.",
    "Values of DATETIME (SoldAt) are compared as exact values; the caller is assumed to pass a soldAt value that occurs in the data, so no rounding of the datetime precision is needed.",
    "The row order of the projections is not defined in the source (no ORDER BY in FindEventsWithGroupBookings, FindMayEvents, FindFirstSalePerEvent, etc.), so the translation has no ORDER BY either, and the caller should compare the rows as a multiset.",
    "The SQL text of each native query is embedded in its Java file and also given as its own SqlQuery file; both use {{schema}} as the table schema.",
    "The {{schema}} placeholder is used in the @Table annotations and in the native SQL; the JPQL text names no tables.",
    "The entity classes keep the source names and have a default (no-argument) constructor implied by the absence of other constructors."
  ]
}
```