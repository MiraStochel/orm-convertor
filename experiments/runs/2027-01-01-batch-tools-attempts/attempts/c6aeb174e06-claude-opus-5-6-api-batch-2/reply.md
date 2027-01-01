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

public class FindTicketsSoldAtQuery {

    // Native SQL: the driver sends the value as DATETIME2, the source sends it as DATETIME.
    // The cast restores the DATETIME rounding, without which the equality misses rows.
    private static final String SQL = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
            """;

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createNativeQuery(SQL)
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

public class FindMembersFromPilsenQuery {

    private static final String JPQL = """
            select m.memberId, m.fullName
            from Member m
            where m.city = :city
            """;

    public static Query findMembersFromPilsen(EntityManager em) {
        // Bound as a parameter, so that the value reaches the server as NVARCHAR (N'...').
        return em.createQuery(JPQL)
                .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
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
import org.hibernate.query.Query;

public class FindEventsWithGroupBookingsQuery {

    // The ticket id is selected beside the entity so that Hibernate does not filter out
    // the repeated events: the source returns one event per matching ticket.
    private static final String JPQL = """
            select e, t.ticketId
            from Event e
            join Ticket t on t.eventId = e.eventId
            where t.seats >= 4
            """;

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        Query<Object[]> query = em.unwrap(Session.class).createQuery(JPQL, Object[].class);
        Query<Event> events = query.setTupleTransformer((tuple, aliases) -> (Event) tuple[0]);
        return events;
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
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

    private static final String JPQL = """
            select t.ticketId, t.seats
            from Ticket t
            order by t.seats desc
            fetch first 3 rows with ties
            """;

    public static Query findLargestBookings(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```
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
import java.time.LocalDateTime;

public class FindMayEventsQuery {

    private static final String JPQL = """
            select e.eventId, e.title
            from Event e
            where e.startsAt >= :rangeStart and e.startsAt < :rangeEnd
            """;

    public static Query findMayEvents(EntityManager em) {
        return em.createQuery(JPQL)
                .setParameter("rangeStart", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("rangeEnd", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
select e.eventId, e.title
from Event e
where e.startsAt >= :rangeStart and e.startsAt < :rangeEnd
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    private static final String JPQL = """
            select e.venueId, cast(count(*) as Integer)
            from Event e
            where e.isCancelled = false
            group by e.venueId
            """;

    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
select e.venueId, cast(count(*) as Integer)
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

    private static final String JPQL = """
            select e.eventId, t.ticketId
            from Event e
            join Ticket t on t.eventId = e.eventId
            where not exists (
                select 1
                from Ticket p
                where p.eventId = e.eventId
                  and (p.soldAt < t.soldAt
                       or (p.soldAt = t.soldAt and p.ticketId < t.ticketId))
            )
            """;

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```
select e.eventId, t.ticketId
from Event e
join Ticket t on t.eventId = e.eventId
where not exists (
    select 1
    from Ticket p
    where p.eventId = e.eventId
      and (p.soldAt < t.soldAt
           or (p.soldAt = t.soldAt and p.ticketId < t.ticketId))
)
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on the translation and was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the code rests on my knowledge of Hibernate ORM 7 and SQL Server.",
    "The package is BoxOffice, the namespace of the input. The query classes keep the source class names (FindTicketsSoldAtQuery, ...), their methods are in camelCase, and the .jpql and .sql files carry the query name.",
    "Properties are spelled in Java camelCase (EventId becomes eventId). The boolean properties keep their names isActive and isCancelled, with the accessors getIsActive/setIsActive and getIsCancelled/setIsCancelled.",
    "Foreign keys are mapped as plain scalar attributes, as in the input; no associations were added.",
    "FindTicketsSoldAt is native SQL and therefore has an .sql file and no .jpql file. Dapper with SqlClient sends the DateTime as DATETIME, while the JDBC driver sends DATETIME2; at compatibility level 160 a comparison of DATETIME with DATETIME2 misses values with fractional milliseconds such as .003, so the parameter is cast to DATETIME.",
    "FindMembersFromPilsen binds the city as a parameter set inside the method, because a literal rendered without the N prefix would lose the character U+0148 in the code page of the collation. The driver default sendStringParametersAsUnicode=true sends it as NVARCHAR.",
    "FindEventsWithGroupBookings must return one Event per matching ticket, duplicates included. Hibernate may filter repeated entities out of a result list that holds only the entity, so the query also selects the ticket id, and a TupleTransformer reduces each row to the Event. Repeated rows refer to the same managed instance.",
    "FindLargestBookings uses the HQL clause 'fetch first 3 rows with ties', an extension of Hibernate to JPQL. As in the source, the order among tickets with equal seats is not defined.",
    "FindMayEvents binds the two date bounds as LocalDateTime parameters set inside the method, in place of the string literals of the source.",
    "CountOpenEventsByVenue casts the count to Integer, because COUNT(*) in T-SQL returns INT while count in HQL returns Long.",
    "FindFirstSalePerEvent replaces CROSS APPLY with TOP (1) by a join with NOT EXISTS. This is equivalent, because TicketId is unique and SoldAt is not nullable; events without tickets are left out, as in the source.",
    "Queries without ORDER BY in the source have none in the translation, so their row order is not defined."
  ]
}
```