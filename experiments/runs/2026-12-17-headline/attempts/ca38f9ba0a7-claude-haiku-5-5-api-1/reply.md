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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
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

    @JdbcTypeCode(SqlTypes.CHAR)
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

public class FindTicketsSoldAtQuery {

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createQuery("""
            SELECT t.ticketId, t.seats
            FROM Ticket AS t
            WHERE t.soldAt = :soldAt
            """)
            .setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```jpql
SELECT t.ticketId, t.seats
FROM Ticket AS t
WHERE t.soldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        return em.createQuery("""
            SELECT m.memberId, m.fullName
            FROM Member AS m
            WHERE m.city = :city
            """)
            .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
SELECT m.memberId, m.fullName
FROM Member AS m
WHERE m.city = :city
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
            FROM Event AS e
            INNER JOIN Ticket AS t ON t.eventId = e.eventId
            WHERE t.seats >= 4
            """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
SELECT e
FROM Event AS e
INNER JOIN Ticket AS t ON t.eventId = e.eventId
WHERE t.seats >= 4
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

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindMayEventsQuery {

    public static Query FindMayEvents(EntityManager em) {
        return em.createQuery("""
            SELECT e.eventId, e.title
            FROM Event AS e
            WHERE e.startsAt >= :startsFrom AND e.startsAt < :startsBefore
            """)
            .setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0))
            .setParameter("startsBefore", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
SELECT e.eventId, e.title
FROM Event AS e
WHERE e.startsAt >= :startsFrom AND e.startsAt < :startsBefore
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        return em.createQuery("""
            SELECT e.venueId, cast(count(e) as Integer) AS events
            FROM Event AS e
            WHERE e.isCancelled = :isCancelled
            GROUP BY e.venueId
            """)
            .setParameter("isCancelled", false);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
SELECT e.venueId, cast(count(e) as Integer) AS events
FROM Event AS e
WHERE e.isCancelled = :isCancelled
GROUP BY e.venueId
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
  "model": "Claude (Anthropic model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the input namespace BoxOffice is used for all files, because the rule says the package is the namespace of the input where it has one; the literal 'Shop' in the template was read as an example, not a requirement.",
    "The {{schema}} placeholder is written verbatim in @Table schema attributes and in SQL text, as the rules require.",
    "Entities map plain columns; Event.venueId and Ticket.eventId/memberId are not mapped as associations, so the tables are mapped as they are.",
    "Java fields are camelCase and getters/setters keep the input property names (for example getVenueId, getIsActive, getIsCancelled).",
    "Query methods returning projections return jakarta.persistence.Query and their rows are Object[] in select-list order; only FindEventsWithGroupBookings returns TypedQuery<Event>.",
    "FindEventsWithGroupBookings: the source INNER JOIN can yield one Event row per qualifying ticket; the JPQL entity join keeps those duplicates, as Dapper does, because Hibernate 6 and later do not deduplicate entity results without DISTINCT.",
    "FindLargestBookings is native SQL because JPQL has no TOP ... WITH TIES; its .sql file is provided and no .jpql file is written for it.",
    "FindFirstSalePerEvent is native SQL because JPQL has no CROSS APPLY; its .sql file is provided and no .jpql file is written for it.",
    "FindMembersFromPilsen: the literal N'Plzeň' is replaced by the parameter :city bound to the value \"Plze\\u0148\" (ň). It is assumed that the JDBC driver sends String parameters as NVARCHAR, so the value is not lost in a code page conversion.",
    "FindMayEvents: the string date literals are replaced by LocalDateTime parameters for 2025-05-01 00:00 (inclusive) and 2025-06-01 00:00 (exclusive); SQL Server's implicit conversion of those literals yields the same instants.",
    "CountOpenEventsByVenue: IsCancelled = 0 is written as a boolean parameter set to false; COUNT is wrapped in cast(... as Integer) so the count is an Integer, matching the int returned by SQL Server COUNT(*).",
    "Member.country is mapped with JdbcTypeCode CHAR to match the CHAR(2) column type.",
    "Date values use LocalDateTime; DATETIME columns have a precision of about 3.33 ms, so an equality comparison on SoldAt could differ if the caller passes a value with finer precision than the stored one.",
    "No persistence.xml, configuration, or connection string is provided, as the rules require."
  ]
}
```