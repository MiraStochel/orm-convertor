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
    @Column(name = "VenueId")
    private int venueId;

    @Column(name = "Name")
    private String name;

    @Column(name = "City")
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
    @Column(name = "MemberId")
    private int memberId;

    @Column(name = "FullName")
    private String fullName;

    @Column(name = "City")
    private String city;

    @Column(name = "Country")
    private String country;

    @Column(name = "JoinedAt")
    private LocalDateTime joinedAt;

    @Column(name = "IsActive")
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
    @Column(name = "EventId")
    private int eventId;

    @Column(name = "VenueId")
    private int venueId;

    @Column(name = "Title")
    private String title;

    @Column(name = "StartsAt")
    private LocalDateTime startsAt;

    @Column(name = "Capacity")
    private int capacity;

    @Column(name = "IsCancelled")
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
    @Column(name = "TicketId")
    private int ticketId;

    @Column(name = "EventId")
    private int eventId;

    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "Seats")
    private int seats;

    @Column(name = "Price")
    private BigDecimal price;

    @Column(name = "SoldAt")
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

    private static final String JPQL = """
        SELECT t.ticketId, t.seats
        FROM Ticket AS t
        WHERE t.soldAt = :soldAt
        """;

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createQuery(JPQL).setParameter("soldAt", soldAt);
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

    private static final String JPQL = """
        SELECT m.memberId, m.fullName
        FROM Member AS m
        WHERE m.city = :city
        """;

    public static Query FindMembersFromPilsen(EntityManager em) {
        // N'Plzeň' is bound as a Unicode string parameter so that "ň" (U+0148) survives intact
        return em.createQuery(JPQL).setParameter("city", "Plze\u0148");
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

    private static final String JPQL = """
        SELECT e
        FROM Event AS e
        JOIN Ticket AS t ON t.eventId = e.eventId
        WHERE t.seats >= 4
        """;

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(JPQL, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
SELECT e
FROM Event AS e
JOIN Ticket AS t ON t.eventId = e.eventId
WHERE t.seats >= 4
```

FILE: FindLargestBookingsQuery.java | SqlQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    private static final String SQL = """
        SELECT TOP (3) WITH TIES t.TicketId, t.Seats
        FROM {{schema}}.Tickets AS t
        ORDER BY t.Seats DESC
        """;

    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery(SQL);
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

    private static final String JPQL = """
        SELECT e.eventId, e.title
        FROM Event AS e
        WHERE e.startsAt >= :startsFrom AND e.startsAt < :startsBefore
        """;

    public static Query FindMayEvents(EntityManager em) {
        return em.createQuery(JPQL)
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

    private static final String JPQL = """
        SELECT e.venueId, CAST(COUNT(e) AS Integer)
        FROM Event AS e
        WHERE e.isCancelled = false
        GROUP BY e.venueId
        """;

    public static Query CountOpenEventsByVenue(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
SELECT e.venueId, CAST(COUNT(e) AS Integer)
FROM Event AS e
WHERE e.isCancelled = false
GROUP BY e.venueId
```

FILE: FindFirstSalePerEventQuery.java | SqlQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    private static final String SQL = """
        SELECT e.EventId, x.TicketId
        FROM {{schema}}.Events AS e
        CROSS APPLY (
            SELECT TOP (1) t.TicketId
            FROM {{schema}}.Tickets AS t
            WHERE t.EventId = e.EventId
            ORDER BY t.SoldAt, t.TicketId
        ) AS x
        """;

    public static Query FindFirstSalePerEvent(EntityManager em) {
        return em.createNativeQuery(SQL);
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is BoxOffice, the namespace of the input.",
    "Table names are Venues, Members, Events and Tickets; the table of Venue is not referenced by any query, so Venues is inferred.",
    "Column names equal the C# property names. DateTime maps to LocalDateTime, decimal to BigDecimal, int? to Integer, bool to boolean.",
    "Entities use field access with @Id on the fields; boolean fields isActive and isCancelled have getters getIsActive/getIsCancelled and setters setIsActive/setIsCancelled.",
    "Venue is mapped although no query uses it. Ticket.Price has no precision or scale, since the input gives none.",
    "Entity names are the class names (Member, Event, Ticket, Venue). The JPQL uses the entity name Member, which is assumed to be accepted by the Hibernate HQL parser.",
    "FindMembersFromPilsen: the literal N'Plzeň' is replaced by a bound string parameter :city with value \"Plze\\u0148\" (U+0148). An unprefixed JPQL literal would go to SQL Server as varchar and lose the character ň, and Hibernate does not emit N'' literals with use_nationalized_character_data off. The comparison under SQL_Latin1_General_CP1_CI_AS is the same as in the source.",
    "FindMayEvents: the date literals are replaced by LocalDateTime parameters for 2025-05-01 00:00 and 2025-06-01 00:00. This is equivalent to the ISO string conversion in SQL Server.",
    "CountOpenEventsByVenue: COUNT is cast to Integer so that the value is an int, as Dapper returns for COUNT(*) in SQL Server, not a Long.",
    "FindEventsWithGroupBookings: no DISTINCT, so the duplicate rows of the inner join are kept, as in Dapper.",
    "FindLargestBookings (TOP (3) WITH TIES) and FindFirstSalePerEvent (CROSS APPLY with TOP) cannot be expressed in JPQL; they are native SQL with a SqlQuery file each. No JpqlQuery file is written for them, since there is no JPQL text.",
    "Neither source query has an ORDER BY except where the SQL states one; no ordering is added to the JPQL queries.",
    "Methods named after the source methods keep their names; the query classes keep the Query suffix and the file name matches the class name. Parameters of the source methods (soldAt) keep their names; parameters introduced for literals are named city, startsFrom and startsBefore.",
    "The SQL text is inlined in the Java files as text blocks, since the caller compiles each Java file as it is."
  ]
}
```