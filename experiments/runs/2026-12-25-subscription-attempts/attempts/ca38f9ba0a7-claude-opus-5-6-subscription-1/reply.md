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
    private Integer venueId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Nationalized
    @Column(name = "City", nullable = false, length = 60)
    private String city;

    public Venue() {
    }

    public Integer getVenueId() {
        return venueId;
    }

    public void setVenueId(Integer venueId) {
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private Integer memberId;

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
    private Boolean isActive;

    public Member() {
    }

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer memberId) {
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

    public Boolean getIsActive() {
        return isActive;
    }

    public void setIsActive(Boolean isActive) {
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private Integer eventId;

    @Column(name = "VenueId", nullable = false)
    private Integer venueId;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 200)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private Integer capacity;

    @Column(name = "IsCancelled", nullable = false)
    private Boolean isCancelled;

    public Event() {
    }

    // Used by the constructor expression of FindEventsWithGroupBookings.
    public Event(Integer eventId, Integer venueId, String title, LocalDateTime startsAt,
                 Integer capacity, Boolean isCancelled) {
        this.eventId = eventId;
        this.venueId = venueId;
        this.title = title;
        this.startsAt = startsAt;
        this.capacity = capacity;
        this.isCancelled = isCancelled;
    }

    public Integer getEventId() {
        return eventId;
    }

    public void setEventId(Integer eventId) {
        this.eventId = eventId;
    }

    public Integer getVenueId() {
        return venueId;
    }

    public void setVenueId(Integer venueId) {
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

    public Integer getCapacity() {
        return capacity;
    }

    public void setCapacity(Integer capacity) {
        this.capacity = capacity;
    }

    public Boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(Boolean isCancelled) {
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
    private Integer ticketId;

    @Column(name = "EventId", nullable = false)
    private Integer eventId;

    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "Seats", nullable = false)
    private Integer seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime soldAt;

    public Ticket() {
    }

    public Integer getTicketId() {
        return ticketId;
    }

    public void setTicketId(Integer ticketId) {
        this.ticketId = ticketId;
    }

    public Integer getEventId() {
        return eventId;
    }

    public void setEventId(Integer eventId) {
        this.eventId = eventId;
    }

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer memberId) {
        this.memberId = memberId;
    }

    public Integer getSeats() {
        return seats;
    }

    public void setSeats(Integer seats) {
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

    // The driver sends the value as datetime2; the cast restores the datetime
    // parameter of the source, so that the equality with the DATETIME column holds.
    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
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

    // The city is bound, not written as a literal, so that it reaches the server as
    // NVARCHAR; \u0148 is the letter n with caron.
    public static Query findMembersFromPilsen(EntityManager em) {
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

public class FindEventsWithGroupBookingsQuery {

    // The source returns an event once per matching ticket. Hibernate removes repeated
    // references to one managed entity from the result list of a query with joins;
    // the constructor expression makes one instance per row and keeps the repetitions.
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String jpql = """
                select new BoxOffice.Event(e.eventId, e.venueId, e.title, e.startsAt, e.capacity, e.isCancelled)
                from Event e
                join Ticket t on t.eventId = e.eventId
                where t.seats >= 4
                """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select new BoxOffice.Event(e.eventId, e.venueId, e.title, e.startsAt, e.capacity, e.isCancelled)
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
import java.time.LocalDateTime;

public class FindMayEventsQuery {

    public static Query findMayEvents(EntityManager em) {
        String jpql = """
                select e.eventId, e.title
                from Event e
                where e.startsAt >= :startsFrom and e.startsAt < :startsBefore
                """;
        return em.createQuery(jpql)
                .setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("startsBefore", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.eventId, e.title
from Event e
where e.startsAt >= :startsFrom and e.startsAt < :startsBefore
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    // COUNT(*) is an INT in T-SQL and a Long in Hibernate; the cast keeps the INT.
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

    // CROSS APPLY (SELECT TOP (1) ...) written as a join to the one ticket that the
    // correlated subquery picks; events without a ticket drop out, as in the source.
    public static Query findFirstSalePerEvent(EntityManager em) {
        String jpql = """
                select e.eventId, x.ticketId
                from Event e
                join Ticket x on x.eventId = e.eventId
                where x.ticketId = (
                    select t.ticketId
                    from Ticket t
                    where t.eventId = e.eventId
                    order by t.soldAt, t.ticketId
                    fetch first 1 rows only
                )
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
select e.eventId, x.ticketId
from Event e
join Ticket x on x.eventId = e.eventId
where x.ticketId = (
    select t.ticketId
    from Ticket t
    where t.eventId = e.eventId
    order by t.soldAt, t.ticketId
    fetch first 1 rows only
)
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of Hibernate ORM 7.4.5.Final described here comes from prior knowledge.",
    "The package is BoxOffice, the namespace of the input. Query classes keep their source names (FindTicketsSoldAtQuery and so on), methods take the Java spelling (findTicketsSoldAt), and the .jpql and .sql files carry the source method name.",
    "Properties take the Java camelCase spelling; IsActive and IsCancelled become the attributes isActive and isCancelled with the accessors getIsActive/setIsActive and getIsCancelled/setIsCancelled. DateTime maps to LocalDateTime, decimal to BigDecimal, and value types to their wrapper classes.",
    "Foreign keys are mapped as plain columns, as in the input classes, without associations.",
    "FindTicketsSoldAt is native SQL and therefore has a .sql file and no .jpql file: Dapper sends the DateTime parameter as datetime, whereas the JDBC driver sends datetime2, which at compatibility level 160 does not equal a DATETIME value whose fraction is a non-terminating multiple of 1/300 second. CAST(:soldAt AS datetime) restores the source comparison.",
    "FindMembersFromPilsen binds the city as a parameter set inside the method, because a string literal rendered without the N prefix would lose the letter n with caron in code page 1252. The letter is written as a Unicode escape so that the source encoding does not matter.",
    "FindEventsWithGroupBookings returns an event once per matching ticket, as the source does. Because Hibernate removes repeated references to the same entity from the result of an entity query with joins, the query uses a constructor expression. The returned Event objects are fully populated but not managed by the entity manager. Event has an additional constructor for this and must not override equals.",
    "FindMayEvents binds the two date limits as LocalDateTime parameters set inside the method; they equal the source's string literals converted to datetime2.",
    "CountOpenEventsByVenue casts the count to Integer, because COUNT(*) is INT in T-SQL while Hibernate returns Long.",
    "FindFirstSalePerEvent replaces CROSS APPLY with a join and a correlated single-row subquery; the rows are the same because TicketId is the primary key and makes the ordering unique.",
    "Where the source has no ORDER BY, or has ties in it, the row order is treated as unspecified."
  ]
}
```