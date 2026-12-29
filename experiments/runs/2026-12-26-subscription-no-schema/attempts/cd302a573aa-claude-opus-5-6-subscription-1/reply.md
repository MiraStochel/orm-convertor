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

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "City", nullable = false)
    private String city;

    public Venue() {
    }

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

    @Column(name = "FullName", nullable = false)
    private String fullName;

    @Column(name = "City")
    private String city;

    @Column(name = "Country")
    private String country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime joinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    public Member() {
    }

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

    @Column(name = "Title", nullable = false)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private int capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean isCancelled;

    public Event() {
    }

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

    @Column(name = "Price", nullable = false)
    private BigDecimal price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime soldAt;

    public Ticket() {
    }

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

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        // The source sends the parameter as datetime (steps of 1/300 s); the JDBC driver sends datetime2.
        // The cast restores the type, and with it the comparison, of the source.
        String sql = """
                SELECT t.TicketId, t.Seats
                FROM {{schema}}.Tickets AS t
                WHERE t.SoldAt = CAST(:soldAt AS datetime)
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
WHERE t.SoldAt = CAST(:soldAt AS datetime)
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query findMembersFromPilsen(EntityManager em) {
        String jpql = """
                select m.memberId, m.fullName
                from Member m
                where m.city = :city
                """;
        // Bound as a parameter, so that it reaches the server as nvarchar like the N'...' literal of the source;
        // a plain '...' literal would lose the letter U+0148 in code page 1252.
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

import org.hibernate.Session;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String jpql = """
                select e, t.ticketId
                from Event e
                join Ticket t on t.eventId = e.eventId
                where t.seats >= 4
                """;
        // The source returns an event once per matching ticket. Hibernate may drop repeated entities from the
        // result of a joined query that selects only the entity, so the row is read as Object[] and then
        // reduced to its event.
        return em.unwrap(Session.class)
                .createQuery(jpql, Object[].class)
                .setTupleTransformer((tuple, aliases) -> (Event) tuple[0]);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select e, t.ticketId
from Event e
join Ticket t on t.eventId = e.eventId
where t.seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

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

public class FindMayEventsQuery {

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

public class CountOpenEventsByVenueQuery {

    public static Query countOpenEventsByVenue(EntityManager em) {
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

public class FindFirstSalePerEventQuery {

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
    "The interface supplied a reminder with the user's e-mail address; it was ignored.",
    "The interface supplied a system prompt with the agent identity, a note on writing speed, the working directory, the platform and shell, the model name and the current date; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM alone.",
    "No query of the input reads the table of Venue; it is assumed to be named Venues, like Members, Events and Tickets.",
    "The primary keys are assumed to be VenueId, MemberId, EventId and TicketId, each a single column. No generation strategy is mapped, because the input shows none and inserts nothing.",
    "The column names are assumed to equal the C# property names. The Java fields carry the same names with a lower-case first letter, and the accessors are get/set plus the property name, also for booleans (getIsCancelled, setIsCancelled, getIsActive, setIsActive).",
    "Properties declared without a question mark are treated as not nullable; City and Country of Member and MemberId of Ticket are nullable.",
    "The package is BoxOffice, the namespace of the input. The query classes keep their source names (for example FindMayEventsQuery), and the methods are named after the source methods with a lower-case first letter.",
    "DateTime is mapped to java.time.LocalDateTime, and the parameter soldAt has that type. The input does not show whether the columns are datetime or datetime2.",
    "FindTicketsSoldAt is native SQL: the .NET provider sends a DateTime parameter as datetime, rounded to 1/300 second, while the JDBC driver sends datetime2. The explicit CAST to datetime keeps the comparison of the source for either column type.",
    "FindMembersFromPilsen binds the city name inside the method as the JPQL parameter city, because a string literal rendered without the N prefix would lose the letter U+0148 under the code page of the database. The method itself takes no additional parameter.",
    "FindEventsWithGroupBookings must return an event once per matching ticket. Because Hibernate may remove repeated entities from a joined query that selects only the entity, the query also selects t.ticketId, is read as Object[] and is reduced to the Event by a TupleTransformer. This uses org.hibernate.Session through em.unwrap, and the returned object is still a TypedQuery<Event>.",
    "FindLargestBookings, FindMayEvents and FindFirstSalePerEvent use HQL extensions of JPQL: fetch first with ties, datetime literals, and join lateral with limit. They are expected to be rendered on SQL Server as TOP with ties, datetime2 literals and CROSS APPLY.",
    "The count in CountOpenEventsByVenue is cast to Integer, because COUNT(*) is an int in the source while the HQL count returns a Long.",
    "Where the source query has no ORDER BY, or leaves ties in it, the order of the rows is not defined and is assumed not to be compared."
  ]
}
```