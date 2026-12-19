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

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "City", nullable = false)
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

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private int MemberId;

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

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Column(name = "Title", nullable = false)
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

import java.math.BigDecimal;
import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

    @Column(name = "Price", nullable = false)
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
            FROM Member m
            WHERE m.City = :city
            """;
        // U+0148 is the 'ň' of Plzeň; the value is bound as a Unicode string, like N'Plzeň' in the source.
        return em.createQuery(jpql).setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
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
```jpql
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
        // TOP (n) WITH TIES is T-SQL and has no JPQL equivalent, so the query is native SQL.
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
            SELECT e.VenueId, COUNT(e)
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
SELECT e.VenueId, COUNT(e)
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
        // For each event, the ticket with the smallest (SoldAt, TicketId), as CROSS APPLY with TOP (1) ORDER BY SoldAt, TicketId.
        String jpql = """
            SELECT e.EventId, t.TicketId
            FROM Event e, Ticket t
            WHERE t.EventId = e.EventId
              AND NOT EXISTS (
                SELECT t2.TicketId
                FROM Ticket t2
                WHERE t2.EventId = e.EventId
                  AND (t2.SoldAt < t.SoldAt OR (t2.SoldAt = t.SoldAt AND t2.TicketId < t.TicketId))
              )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
SELECT e.EventId, t.TicketId
FROM Event e, Ticket t
WHERE t.EventId = e.EventId
  AND NOT EXISTS (
    SELECT t2.TicketId
    FROM Ticket t2
    WHERE t2.EventId = e.EventId
      AND (t2.SoldAt < t.SoldAt OR (t2.SoldAt = t.SoldAt AND t2.TicketId < t.TicketId))
  )
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input.",
    "Table names are Venues, Members, Events and Tickets; Venues is inferred from the Venue class, since no query reads it. Venue is mapped although no query uses it.",
    "Column names equal the C# property names. Primary keys are the first Id property of each class, mapped without generation strategy because the translated code only reads.",
    "Nullability follows the C# declarations: string?, int? and nothing else are nullable (Member.City, Member.Country, Ticket.MemberId). Price has no precision or scale because the input gives none.",
    "Field and accessor names keep the C# property spelling (e.g. TicketId, getIsActive), as the rules ask to keep names unless Hibernate requires otherwise.",
    "Method names keep the source spelling (FindTicketsSoldAt, ...), and each JPQL file is named after its method; the Java class name equals the file name, as in the input file names.",
    "DateTime maps to java.time.LocalDateTime, bool to boolean, int? to Integer, decimal to BigDecimal.",
    "FindMembersFromPilsen: the N'Plzeň' literal is replaced by a named parameter bound inside the method to U+0148-containing string 'Plzeň', to avoid relying on Unicode literal rendering by Hibernate for SQL Server; the bound value is a Unicode string as N'' would be.",
    "FindMayEvents: the string bounds '2025-05-01' and '2025-06-01' become LocalDateTime parameters at midnight; SQL Server converts the string literals to the same datetime values, so the rows are the same.",
    "FindEventsWithGroupBookings: the INNER JOIN is kept as an entity join, so an event is returned once per qualifying ticket, as Dapper returns one row per joined row. Hibernate returns duplicates unless distinct is used, which is not done here.",
    "FindLargestBookings is native SQL because TOP (n) WITH TIES has no JPQL equivalent; it is delivered as FindLargestBookings.sql and no .jpql file is given for it.",
    "CountOpenEventsByVenue: COUNT is a Long in JPA, while Dapper returns the SQL int; the values are numerically equal but the Java types differ. The output alias Events is dropped because it has no effect on the rows.",
    "FindFirstSalePerEvent: the CROSS APPLY with TOP (1) ORDER BY SoldAt, TicketId is rewritten with NOT EXISTS, which selects the single ticket with the smallest (SoldAt, TicketId) per event that has at least one ticket, the same rows as CROSS APPLY.",
    "The projections return Object[] rows in select-list order, as the rules require; the queries are returned as jakarta.persistence.Query, and the Event query as TypedQuery<Event>.",
    "The {{schema}} placeholder is written in table annotations and in the native SQL text, as the rules require."
  ]
}
```