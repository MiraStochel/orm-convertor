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
    private int venueId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "City", nullable = false, length = 60)
    private String city;

    public int getVenueId() {
        return venueId;
    }

    public void setVenueId(int venueId) {
        this.venueId = venueId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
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
    private int memberId;

    @Column(name = "FullName", nullable = false, length = 100)
    private String fullName;

    @Column(name = "City", length = 60)
    private String city;

    @Column(name = "Country", length = 2)
    private String country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime joinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    public int getMemberId() {
        return memberId;
    }

    public void setMemberId(int memberId) {
        this.memberId = memberId;
    }

    public String getFullName() {
        return fullName;
    }

    public void setFullName(String fullName) {
        this.fullName = fullName;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public LocalDateTime getJoinedAt() {
        return joinedAt;
    }

    public void setJoinedAt(LocalDateTime joinedAt) {
        this.joinedAt = joinedAt;
    }

    public boolean getIsActive() {
        return isActive;
    }

    public void setIsActive(boolean isActive) {
        this.isActive = isActive;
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
    private int eventId;

    @Column(name = "VenueId", nullable = false)
    private int venueId;

    @Column(name = "Title", nullable = false, length = 200)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private int capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean isCancelled;

    public int getEventId() {
        return eventId;
    }

    public void setEventId(int eventId) {
        this.eventId = eventId;
    }

    public int getVenueId() {
        return venueId;
    }

    public void setVenueId(int venueId) {
        this.venueId = venueId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public LocalDateTime getStartsAt() {
        return startsAt;
    }

    public void setStartsAt(LocalDateTime startsAt) {
        this.startsAt = startsAt;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int capacity) {
        this.capacity = capacity;
    }

    public boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.isCancelled = isCancelled;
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
    private int ticketId;

    @Column(name = "EventId", nullable = false)
    private int eventId;

    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "Seats", nullable = false)
    private int seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime soldAt;

    public int getTicketId() {
        return ticketId;
    }

    public void setTicketId(int ticketId) {
        this.ticketId = ticketId;
    }

    public int getEventId() {
        return eventId;
    }

    public void setEventId(int eventId) {
        this.eventId = eventId;
    }

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer memberId) {
        this.memberId = memberId;
    }

    public int getSeats() {
        return seats;
    }

    public void setSeats(int seats) {
        this.seats = seats;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public LocalDateTime getSoldAt() {
        return soldAt;
    }

    public void setSoldAt(LocalDateTime soldAt) {
        this.soldAt = soldAt;
    }
}
```

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

import java.time.LocalDateTime;

public final class FindTicketsSoldAtQuery {

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        // The driver sends a LocalDateTime as DATETIME2. Compared with it, the DATETIME column is widened
        // (.347 becomes .3466667) and no longer equals the parameter; the cast compares DATETIME with DATETIME.
        String sql = """
                SELECT t.TicketId, t.Seats
                FROM {{schema}}.Tickets AS t
                WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
                """;
        return em.createNativeQuery(sql)
                .setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindMembersFromPilsenQuery {

    public static Query findMembersFromPilsen(EntityManager em) {
        // An HQL string literal is rendered without the N prefix and would lose the n with caron (U+0148)
        // in code page 1252; a parameter reaches the server as NVARCHAR.
        String jpql = """
                select m.memberId, m.fullName
                from Member m
                where m.city = :city
                """;
        return em.createQuery(jpql)
                .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
select m.memberId, m.fullName
from Member m
where m.city = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindEventsWithGroupBookingsQuery {

    // Native, because Hibernate removes duplicate entities from the result of an HQL query,
    // while the source returns one Event per matching ticket.
    @SuppressWarnings("unchecked")
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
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
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLargestBookingsQuery {

    public static Query findLargestBookings(EntityManager em) {
        String jpql = """
                select t.ticketId, t.seats
                from Ticket t
                order by t.seats desc
                fetch first 3 rows with ties
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```jpql
select t.ticketId, t.seats
from Ticket t
order by t.seats desc
fetch first 3 rows with ties
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindMayEventsQuery {

    public static Query findMayEvents(EntityManager em) {
        String jpql = """
                select e.eventId, e.title
                from Event e
                where e.startsAt >= datetime 2025-05-01 00:00:00
                  and e.startsAt < datetime 2025-06-01 00:00:00
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.eventId, e.title
from Event e
where e.startsAt >= datetime 2025-05-01 00:00:00
  and e.startsAt < datetime 2025-06-01 00:00:00
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class CountOpenEventsByVenueQuery {

    public static Query countOpenEventsByVenue(EntityManager em) {
        // COUNT(*) is an int in T-SQL but a Long in HQL; the cast keeps the type of the source.
        String jpql = """
                select e.venueId, cast(count(*) as Integer) as Events
                from Event e
                where e.isCancelled = false
                group by e.venueId
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
select e.venueId, cast(count(*) as Integer) as Events
from Event e
where e.isCancelled = false
group by e.venueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindFirstSalePerEventQuery {

    public static Query findFirstSalePerEvent(EntityManager em) {
        String jpql = """
                select e.eventId, x.ticketId
                from Event e
                join lateral (
                    select t.ticketId as ticketId
                    from Ticket t
                    where t.eventId = e.eventId
                    order by t.soldAt, t.ticketId
                    limit 1
                ) x
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
select e.eventId, x.ticketId
from Event e
join lateral (
    select t.ticketId as ticketId
    from Ticket t
    where t.eventId = e.eventId
    order by t.soldAt, t.ticketId
    limit 1
) x
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Code, built on the Claude Agent SDK): agent identity, general instructions, the model name and an environment description (working directory, platform, shell, OS version, date). Ignored for the translation.",
    "System reminder added by the interface: the e-mail address of the user's account (its value is not repeated here). Ignored for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run. The translation rests on what I know of Hibernate ORM 7, the SQL Server JDBC driver and SQL Server.",
    "The package is BoxOffice, the namespace of the input. The query classes keep their source names (FindTicketsSoldAtQuery and so on), and each Java file is named after its class. Methods and properties are written in Java camel case. The .jpql and .sql files carry the name of the source query.",
    "IsActive and IsCancelled became the attributes isActive and isCancelled with the accessors getIsActive/setIsActive and getIsCancelled/setIsCancelled, so that the property names stay those of the input.",
    "DateTime is mapped to java.time.LocalDateTime, decimal to java.math.BigDecimal and int? to Integer. The parameter soldAt is therefore a LocalDateTime.",
    "The input has no navigation properties, so the foreign keys are mapped as plain columns and no association was added.",
    "findTicketsSoldAt is native SQL. Dapper sends soldAt as datetime, while the JDBC driver sends a LocalDateTime as datetime2. At compatibility level 160 the datetime column would be converted to datetime2 with full precision, so a stored .347 (.3466667) would not equal the parameter .3470000. CAST(:soldAt AS DATETIME) restores the comparison of the source. An HQL cast to LocalDateTime would render datetime2, so it does not help.",
    "findMembersFromPilsen binds the constant 'Plzeň' as the query parameter :city, although the source has a literal and its method no parameter. Hibernate would render an HQL string literal without the N prefix, and the character ň does not exist in code page 1252. The parameter is sent as nvarchar because sendStringParametersAsUnicode is true. The Java source writes the character as a Unicode escape, so it does not depend on the source encoding.",
    "findEventsWithGroupBookings is native SQL. Hibernate removes duplicate entities from the result list of an HQL query that selects an entity over a join, while the source returns one Event per matching ticket. The native query keeps every row; repeated rows are the same managed instance.",
    "findLargestBookings uses the HQL clause 'fetch first 3 rows with ties', which SQL Server receives as TOP with ties. The order among rows with equal Seats is unspecified, as in the source.",
    "findMayEvents uses HQL datetime literals in place of the string literals, because Hibernate does not accept a comparison of a LocalDateTime attribute with a string. StartsAt is DATETIME2(0), so the bounds are the same.",
    "countOpenEventsByVenue casts count(*) to Integer, because COUNT(*) returns int in the source and Long in HQL.",
    "findFirstSalePerEvent expresses CROSS APPLY as an inner 'join lateral', so events without tickets are left out, as in the source.",
    "The .jpql files contain HQL. The datetime literals, 'with ties', 'join lateral' and 'limit' are Hibernate extensions of JPQL.",
    "A query written as native SQL has a .sql file and no .jpql file, because it has no JPQL text."
  ]
}
```