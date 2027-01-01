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
    private int venueId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Nationalized
    @Column(name = "City", nullable = false, length = 60)
    private String city;

    public int getVenueId() { return venueId; }
    public void setVenueId(int venueId) { this.venueId = venueId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }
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
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {
    @Id
    @Column(name = "MemberId", nullable = false)
    private int memberId;

    @Nationalized
    @Column(name = "FullName", nullable = false, length = 100)
    private String fullName;

    @Nationalized
    @Column(name = "City", length = 60)
    private String city;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "Country", length = 2)
    private String country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime joinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    public int getMemberId() { return memberId; }
    public void setMemberId(int memberId) { this.memberId = memberId; }

    public String getFullName() { return fullName; }
    public void setFullName(String fullName) { this.fullName = fullName; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }

    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }

    public LocalDateTime getJoinedAt() { return joinedAt; }
    public void setJoinedAt(LocalDateTime joinedAt) { this.joinedAt = joinedAt; }

    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }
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
    private int eventId;

    @Column(name = "VenueId", nullable = false)
    private int venueId;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 200)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private int capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean isCancelled;

    public int getEventId() { return eventId; }
    public void setEventId(int eventId) { this.eventId = eventId; }

    public int getVenueId() { return venueId; }
    public void setVenueId(int venueId) { this.venueId = venueId; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public LocalDateTime getStartsAt() { return startsAt; }
    public void setStartsAt(LocalDateTime startsAt) { this.startsAt = startsAt; }

    public int getCapacity() { return capacity; }
    public void setCapacity(int capacity) { this.capacity = capacity; }

    public boolean getIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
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

    public int getTicketId() { return ticketId; }
    public void setTicketId(int ticketId) { this.ticketId = ticketId; }

    public int getEventId() { return eventId; }
    public void setEventId(int eventId) { this.eventId = eventId; }

    public Integer getMemberId() { return memberId; }
    public void setMemberId(Integer memberId) { this.memberId = memberId; }

    public int getSeats() { return seats; }
    public void setSeats(int seats) { this.seats = seats; }

    public BigDecimal getPrice() { return price; }
    public void setPrice(BigDecimal price) { this.price = price; }

    public LocalDateTime getSoldAt() { return soldAt; }
    public void setSoldAt(LocalDateTime soldAt) { this.soldAt = soldAt; }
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
        // The driver sends a datetime2; the cast rounds it to the datetime the source sends.
        String sql = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS datetime)
            """;
        return em.createNativeQuery(sql).setParameter("soldAt", soldAt);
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
        // Bound as a parameter so that the value reaches the server as NVARCHAR.
        String jpql = """
            select m.memberId, m.fullName
            from Member m
            where m.city = :city
            """;
        return em.createQuery(jpql).setParameter("city", "Plze\u0148");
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
import org.hibernate.query.Query;

public class FindEventsWithGroupBookingsQuery {
    @SuppressWarnings("unchecked")
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        // The source returns an event once per matching ticket. Hibernate drops repeated
        // entities from a result of entities alone, so the ticket id is selected as well
        // and the transformer keeps only the event of each row.
        String jpql = """
            select e, t.ticketId
            from Event e
            join Ticket t on t.eventId = e.eventId
            where t.seats >= 4
            """;
        Query<Object[]> query = em.createQuery(jpql, Object[].class).unwrap(Query.class);
        return query.setTupleTransformer((tuple, aliases) -> (Event) tuple[0]);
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
            where e.startsAt >= {ts '2025-05-01 00:00:00'}
              and e.startsAt < {ts '2025-06-01 00:00:00'}
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.eventId, e.title
from Event e
where e.startsAt >= {ts '2025-05-01 00:00:00'}
  and e.startsAt < {ts '2025-06-01 00:00:00'}
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {
    public static Query countOpenEventsByVenue(EntityManager em) {
        String jpql = """
            select e.venueId, count(*) as Events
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
select e.venueId, count(*) as Events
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
  "model": "Claude (made by Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input. Property and method names start with a lower-case letter, as Java requires by convention; the query classes keep their source names.",
    "Foreign keys stay plain scalar properties (venueId, eventId, memberId), as in the input classes; no associations were added.",
    "findTicketsSoldAt: Dapper sends a DateTime parameter as datetime, while the JDBC driver sends a LocalDateTime as datetime2, which does not equal datetime values with fractional thirds of a hundredth of a second at compatibility level 160. The query is therefore native SQL that casts the parameter to datetime.",
    "findMembersFromPilsen: the literal N'Plzeň' is bound inside the method as the parameter :city, so that it reaches the server as Unicode; the method itself takes no extra parameter.",
    "findEventsWithGroupBookings: the source returns an event once per matching ticket. The check showed that selecting the entity alone gave other rows, which I take to be Hibernate removing repeated entities; the query also selects the ticket id and a tuple transformer returns only the Event. Repeated rows of one event are the same managed instance, whereas Dapper creates a separate object per row.",
    "countOpenEventsByVenue: count(*) is returned as Long in Hibernate, where the source returns a 32-bit int; the values are the same.",
    "findFirstSalePerEvent: CROSS APPLY is written as an HQL inner lateral join, which omits events without tickets, as the source does.",
    "Queries without ORDER BY promise no row order, as in the source."
  ]
}
```