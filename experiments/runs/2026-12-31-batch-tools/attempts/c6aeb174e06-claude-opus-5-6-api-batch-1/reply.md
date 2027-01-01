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

    @Column(name = "Country", length = 2, columnDefinition = "char(2)")
    private String country;

    @Column(name = "JoinedAt", nullable = false, columnDefinition = "datetime")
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

    @Column(name = "StartsAt", nullable = false, columnDefinition = "datetime2(0)")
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

    @Column(name = "SoldAt", nullable = false, columnDefinition = "datetime")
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

    // The driver sends the parameter as datetime2(7); the source sends it as datetime.
    // The cast restores the datetime comparison against the DATETIME column.
    private static final String SQL = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS datetime)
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
WHERE t.SoldAt = CAST(:soldAt AS datetime)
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
        // Bound as an nvarchar parameter, so that U+0148 is not lost in a varchar literal.
        return em.createQuery(JPQL)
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

    // Native SQL: the source returns one Event per matching ticket, duplicates included,
    // while Hibernate may filter repeated entities out of the result of a JPQL join.
    private static final String SQL = """
            SELECT e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled
            FROM {{schema}}.Events AS e
            INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;

    @SuppressWarnings("unchecked")
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return (TypedQuery<Event>) em.createNativeQuery(SQL, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.sql | SqlQuery
```sql
SELECT e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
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

    private static final String JPQL = """
            select e.eventId, e.title
            from Event e
            where e.startsAt >= datetime 2025-05-01 00:00:00
              and e.startsAt < datetime 2025-06-01 00:00:00
            """;

    public static Query findMayEvents(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL = """
            select e.eventId, x.ticketId
            from Event e
            join Ticket x on x.eventId = e.eventId
            where x.ticketId = (
                select t.ticketId
                from Ticket t
                where t.eventId = e.eventId
                order by t.soldAt, t.ticketId
                limit 1
            )
            """;

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createQuery(JPQL);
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
    limit 1
)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied outside this message about how to state time estimates; it had no bearing on the translation and was not used"
  ],
  "assumptions": [
    "The code was neither compiled nor run; it rests on knowledge of Hibernate ORM 7, Jakarta Persistence 3.2 and SQL Server.",
    "The package is BoxOffice, the namespace of the input. Query classes keep their source names (for example FindTicketsSoldAtQuery); methods and properties use Java camelCase, and the .jpql and .sql files carry the source method name.",
    "The bool properties IsActive and IsCancelled are the attributes isActive and isCancelled with the accessors getIsActive/setIsActive and getIsCancelled/setIsCancelled.",
    "DateTime maps to java.time.LocalDateTime, decimal to BigDecimal, int? to Integer. The foreign keys stay plain scalar attributes, as in the input; no associations were added.",
    "NVARCHAR columns carry org.hibernate.annotations.Nationalized, which is part of hibernate-core.",
    "findTicketsSoldAt is native SQL: the source sends the parameter as datetime, whereas the JDBC driver sends datetime2(7), and at compatibility level 160 a DATETIME column with fractional seconds would not equal it. CAST(:soldAt AS datetime) restores the source comparison.",
    "findMembersFromPilsen binds the constant city as a parameter named city, set inside the method, so that it reaches the server as nvarchar; a literal without the N prefix would lose the character U+0148. The method has no additional argument.",
    "findEventsWithGroupBookings is native SQL mapped to Event: the source returns one row per matching ticket, duplicates included, and Hibernate can filter duplicate entities out of a JPQL query with a join. Repeated rows are the same managed instance in the list. e.* is written out as the six mapped columns.",
    "The cast to TypedQuery<Event> relies on the native query object of Hibernate implementing TypedQuery.",
    "findLargestBookings uses the HQL clause 'fetch first 3 rows with ties' for TOP (3) WITH TIES; the order among equal seats is undefined, as in the source.",
    "findMayEvents uses HQL datetime literals at midnight, the value that the source strings convert to.",
    "countOpenEventsByVenue casts the count to Integer, because COUNT(*) in the source returns int while JPQL count returns Long.",
    "findFirstSalePerEvent replaces CROSS APPLY with a join to Ticket restricted by a correlated subquery that picks the first ticket; TicketId is the primary key, so the rows are the same, and events without tickets are left out as in the source.",
    "Queries without ORDER BY in the source have no guaranteed row order, and none was added."
  ]
}
```