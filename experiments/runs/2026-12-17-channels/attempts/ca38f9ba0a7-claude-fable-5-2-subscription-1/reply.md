FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {

    @Id
    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Nationalized
    @Column(name = "City", nullable = false, length = 60)
    private String City;

    public Venue() {
    }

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
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private int MemberId;

    @Nationalized
    @Column(name = "FullName", nullable = false, length = 100)
    private String FullName;

    @Nationalized
    @Column(name = "City", nullable = true, length = 60)
    private String City;

    @Column(name = "Country", nullable = true, length = 2)
    private String Country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public Member() {
    }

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

    public void setIsActive(boolean isActive) {
        this.IsActive = isActive;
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 200)
    private String Title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Event() {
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

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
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

    public Ticket() {
    }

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

FILE: FindTicketsSoldAt.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAt {

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        String sql = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS datetime)""";
        return em.createNativeQuery(sql)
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

FILE: FindMembersFromPilsen.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsen {

    public static Query findMembersFromPilsen(EntityManager em) {
        String jpql = """
            SELECT m.MemberId, m.FullName
            FROM Member m
            WHERE m.City = :city""";
        // "Plze\u0148" is the Unicode string of the source literal N'Plzen' with n-caron (U+0148).
        return em.createQuery(jpql)
                .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
SELECT m.MemberId, m.FullName
FROM Member m
WHERE m.City = :city
```

FILE: FindEventsWithGroupBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookings {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String jpql = """
            SELECT e
            FROM Event e
            INNER JOIN Ticket t ON t.EventId = e.EventId
            WHERE t.Seats >= 4""";
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
SELECT e
FROM Event e
INNER JOIN Ticket t ON t.EventId = e.EventId
WHERE t.Seats >= 4
```

FILE: FindLargestBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookings {

    public static Query findLargestBookings(EntityManager em) {
        String jpql = """
            SELECT t.TicketId, t.Seats
            FROM Ticket t
            ORDER BY t.Seats DESC
            FETCH FIRST 3 ROWS WITH TIES""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```
SELECT t.TicketId, t.Seats
FROM Ticket t
ORDER BY t.Seats DESC
FETCH FIRST 3 ROWS WITH TIES
```

FILE: FindMayEvents.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEvents {

    public static Query findMayEvents(EntityManager em) {
        String jpql = """
            SELECT e.EventId, e.Title
            FROM Event e
            WHERE e.StartsAt >= datetime 2025-05-01 00:00:00 AND e.StartsAt < datetime 2025-06-01 00:00:00""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
SELECT e.EventId, e.Title
FROM Event e
WHERE e.StartsAt >= datetime 2025-05-01 00:00:00 AND e.StartsAt < datetime 2025-06-01 00:00:00
```

FILE: CountOpenEventsByVenue.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenue {

    public static Query countOpenEventsByVenue(EntityManager em) {
        String jpql = """
            SELECT e.VenueId, CAST(COUNT(*) AS Integer) AS Events
            FROM Event e
            WHERE e.IsCancelled = false
            GROUP BY e.VenueId""";
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
SELECT e.VenueId, CAST(COUNT(*) AS Integer) AS Events
FROM Event e
WHERE e.IsCancelled = false
GROUP BY e.VenueId
```

FILE: FindFirstSalePerEvent.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEvent {

    public static Query findFirstSalePerEvent(EntityManager em) {
        String jpql = """
            SELECT e.EventId, x.TicketId
            FROM Event e
            JOIN LATERAL (
                SELECT t.TicketId AS TicketId
                FROM Ticket t
                WHERE t.EventId = e.EventId
                ORDER BY t.SoldAt, t.TicketId
                FETCH FIRST 1 ROWS ONLY
            ) x""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```
SELECT e.EventId, x.TicketId
FROM Event e
JOIN LATERAL (
    SELECT t.TicketId AS TicketId
    FROM Ticket t
    WHERE t.EventId = e.EventId
    ORDER BY t.SoldAt, t.TicketId
    FETCH FIRST 1 ROWS ONLY
) x
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface describing the environment (working directory, platform, shell, OS version, current date, model name) - ignored for the translation, used only to name the model in this report.",
    "A system reminder from the interface carrying the user's e-mail address - ignored and not reproduced."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7 and SQL Server and is untested.",
    "Package: the input namespace is BoxOffice, so every file uses 'package BoxOffice;' (the 'package Shop;' in the task text is read as a placeholder for the input namespace).",
    "Entity attributes keep the PascalCase names of the C# properties as Java field names (EventId, StartsAt, IsCancelled, ...). Annotations sit on the fields (field access), so JPQL uses these names. Getters and setters are getX/setX, including getIsCancelled/setIsCancelled and getIsActive/setIsActive for the booleans.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal -> java.math.BigDecimal, DateTime -> java.time.LocalDateTime, bool -> boolean. Foreign-key columns stay scalar attributes as in the input; no associations are mapped.",
    "Table and column names are given explicitly and assume Hibernate's default (identity) physical naming strategy and a SQL Server dialect. Every table has schema = \"{{schema}}\".",
    "NVARCHAR columns carry org.hibernate.annotations.Nationalized so that string values compared with them are bound as NVARCHAR; Members.Country (CHAR(2)) is left as a plain String.",
    "FindTicketsSoldAt is a native query with an .sql file and no .jpql file. Dapper sends a .NET DateTime as a SQL Server datetime parameter, rounded to 1/300 s, whereas the Microsoft JDBC driver sends a LocalDateTime as datetime2. On SQL Server 2022 a DATETIME column compared with a datetime2 value does not match for milliseconds such as .003 or .007. The parameter is therefore converted with CAST(:soldAt AS datetime), which HQL cannot express because its cast target would be datetime2.",
    "The soldAt parameter of findTicketsSoldAt is typed java.time.LocalDateTime.",
    "FindMembersFromPilsen: the source literal N'Plzen' (with n-caron) is passed as an internally set parameter :city instead of an HQL string literal, because I could not be sure Hibernate renders the literal with the N prefix; without it the character could be lost in a non-Czech code page. The Java source writes it as the escape \\u0148 so the file does not depend on source encoding. The method still takes only the EntityManager.",
    "FindEventsWithGroupBookings keeps the duplicates of the source: one Event per matching ticket. It uses an entity join without DISTINCT and without a collection fetch, so Hibernate does not de-duplicate; repeated rows are the same managed Event instance.",
    "FindLargestBookings: TOP (3) WITH TIES is written as HQL 'FETCH FIRST 3 ROWS WITH TIES', which the SQL Server dialect should render as TOP ... WITH TIES.",
    "FindMayEvents: the string literals '2025-05-01' and '2025-06-01', which SQL Server converts to midnight datetime2 values, are written as HQL datetime literals 'datetime 2025-05-01 00:00:00' and 'datetime 2025-06-01 00:00:00'.",
    "CountOpenEventsByVenue: T-SQL COUNT(*) returns int and Dapper yields a .NET int, so the count is cast to Integer (HQL count would otherwise return Long). IsCancelled = 0 is written as IsCancelled = false on the BIT column. The alias Events is kept but does not affect the Object[] rows.",
    "FindFirstSalePerEvent: CROSS APPLY (SELECT TOP (1) ... ORDER BY ...) is written as an HQL inner 'JOIN LATERAL' subquery with 'FETCH FIRST 1 ROWS ONLY', which the SQL Server dialect should render as CROSS APPLY with TOP; events without tickets are omitted, as in the source.",
    "Projection queries return Object[] rows in the order of the source select list, with Integer for INT columns and String for NVARCHAR columns.",
    "Row order is as unspecified as in the source; only FindLargestBookings is ordered (by Seats descending, ties in no defined order)."
  ]
}
```