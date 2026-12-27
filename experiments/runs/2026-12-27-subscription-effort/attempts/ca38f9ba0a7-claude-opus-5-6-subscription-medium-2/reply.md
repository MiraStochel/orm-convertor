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

    // The driver sends a LocalDateTime as datetime2; the cast restores the datetime
    // parameter of the source, so that values such as .003 and .007 compare equal.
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
        // Bound as a parameter so that it reaches the server as Unicode, like N'...' in the source.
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

    private static final String JPQL = """
            select e
            from Event e
            join Ticket t on t.eventId = e.eventId
            where t.seats >= 4
            """;

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(JPQL, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select e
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

    private static final String JPQL = """
            select e.eventId, e.title
            from Event e
            where e.startsAt >= :fromInclusive and e.startsAt < :toExclusive
            """;

    public static Query findMayEvents(EntityManager em) {
        return em.createQuery(JPQL)
                .setParameter("fromInclusive", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("toExclusive", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.eventId, e.title
from Event e
where e.startsAt >= :fromInclusive and e.startsAt < :toExclusive
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    private static final String JPQL = """
            select e.venueId, cast(count(*) as Integer) as Events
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

    private static final String JPQL = """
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

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createQuery(JPQL);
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
    "The interface supplied the user's email address; it was ignored and not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (Claude Agent SDK identity, handling of time estimates and of downloaded files); they did not affect the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM and SQL Server only.",
    "The package is BoxOffice, the namespace of the input. The query classes keep their source names (FindTicketsSoldAtQuery and so on) and the files are named after them; the methods are the source names in camelCase; the .jpql and .sql files carry the source method name.",
    "Properties are spelled in camelCase, as is the Java convention (EventId becomes eventId with getEventId/setEventId). The booleans keep their full name: isActive and isCancelled, with getIsActive/setIsActive and getIsCancelled/setIsCancelled.",
    "DateTime is translated to java.time.LocalDateTime, also for the parameter soldAt; decimal is translated to BigDecimal and int? to Integer.",
    "The input has no navigation properties, so foreign keys are mapped as plain columns and no associations were added.",
    "findTicketsSoldAt is native SQL: the source sends soldAt as datetime, while the JDBC driver sends a LocalDateTime as datetime2, which does not compare equal to datetime values with fractions such as .003 or .007 at compatibility level 160. The cast to datetime restores the source's comparison and rounding.",
    "findMembersFromPilsen binds the city as a parameter set inside the method, because an HQL string literal could be rendered without the N prefix and lose the letter \u0148. The value is written with a Unicode escape to be independent of the source file encoding.",
    "findMayEvents binds the two date bounds as LocalDateTime parameters set inside the method, at midnight, which is what the source's literals convert to against a datetime2(0) column.",
    "findEventsWithGroupBookings deliberately has no distinct: an event is returned once per matching ticket, as in the source. Repeated rows are the same managed instance.",
    "findLargestBookings uses the HQL clause 'fetch first 3 rows with ties', a Hibernate extension to JPQL expected to render as TOP (3) WITH TIES. The order among tied rows is undefined, as in the source.",
    "countOpenEventsByVenue casts the count to Integer, because COUNT(*) is an int in T-SQL while HQL count returns Long.",
    "findFirstSalePerEvent uses the HQL 'join lateral' with 'limit 1', Hibernate extensions to JPQL expected to render as CROSS APPLY with TOP (1); events without tickets are left out, as in the source.",
    "Queries without ORDER BY in the source have none in the translation, so their row order is undefined in both.",
    "NVARCHAR columns are marked @Nationalized; the columnDefinition values only document the existing column types, since no schema is generated."
  ]
}
```