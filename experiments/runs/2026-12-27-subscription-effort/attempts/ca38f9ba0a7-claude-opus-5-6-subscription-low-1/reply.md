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
import org.hibernate.annotations.Nationalized;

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

    // The driver sends a LocalDateTime as datetime2; the cast restores the datetime
    // parameter of the source, so that the value is rounded as the column is.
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

    // The city is bound as a Unicode parameter: a literal without the N prefix
    // would lose the letter U+0148 in the code page of the database.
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
import org.hibernate.Session;

public class FindEventsWithGroupBookingsQuery {

    // The source returns an event once per matching ticket. Hibernate may remove repeated
    // entities from the result of a query that selects only an entity, so the ticket id is
    // selected too and each row is then reduced to its event.
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String jpql = """
                select e, t.ticketId
                from Event e
                join Ticket t on t.eventId = e.eventId
                where t.seats >= 4
                """;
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
                select e.venueId, cast(count(*) as Integer)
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
    "A system reminder with the user's email address, supplied by the interface; ignored and not used in the translation.",
    "A system prompt with a description of the environment (agent identity, working directory, platform, shell, model name, current date) and general instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7 and SQL Server only.",
    "The package is BoxOffice, the namespace of the input. The query classes keep their source names (for example FindTicketsSoldAtQuery) and their files are named after them; the methods, Java fields and properties use Java camel case; the .jpql and .sql files carry the source method name.",
    "DateTime is mapped to java.time.LocalDateTime, decimal to BigDecimal, int? to Integer. The boolean properties IsActive and IsCancelled have the accessors getIsActive/setIsActive and getIsCancelled/setIsCancelled.",
    "The foreign keys stay plain scalar properties, as in the input; no associations were added.",
    "The NVARCHAR columns are marked with Hibernate's @Nationalized.",
    "FindTicketsSoldAt is native SQL: the source sends @soldAt as datetime, whereas the JDBC driver sends datetime2, which at compatibility level 160 does not equal a datetime with fractional milliseconds such as .003 or .007. CAST(:soldAt AS datetime) restores the source comparison. It has no .jpql file because it has no JPQL text.",
    "FindMembersFromPilsen binds the constant city inside the method as the parameter :city, because a literal rendered without the N prefix could lose the letter U+0148. The method itself takes no additional parameter.",
    "FindEventsWithGroupBookings must return an event once per matching ticket. As Hibernate may remove repeated entities when only an entity is selected, the JPQL also selects t.ticketId and a tuple transformer reduces each row to its Event. Repeated rows are the same managed instance.",
    "FindLargestBookings, FindMayEvents and FindFirstSalePerEvent use HQL extensions of Hibernate (FETCH FIRST ... WITH TIES, datetime literals, FETCH FIRST in a subquery) that are not standard JPQL.",
    "CountOpenEventsByVenue casts the count to Integer, because COUNT(*) in the source returns int while count in HQL returns Long.",
    "FindFirstSalePerEvent replaces CROSS APPLY with a join to the ticket whose key equals the first ticket of the event; TicketId is the primary key, so the rows are the same, and events without tickets are left out as in the source.",
    "Row order is significant only where the source has an ORDER BY; the order among ties in FindLargestBookings is undefined in the source and in the translation."
  ]
}
```