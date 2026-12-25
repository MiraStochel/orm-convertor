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

    // The driver sends date-time parameters as datetime2; the cast restores the
    // datetime parameter of the source, so equality on the DATETIME column holds
    // for values with fractional seconds too.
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

    // The city is bound as a Unicode parameter, which corresponds to the N'...'
    // literal of the source; \u0148 is the letter n with caron.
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

    // One row per matching ticket, as in the source: an event may repeat.
    // Hibernate removes repeated entities from the result list of a JPQL query
    // that selects one entity over a join; a native query keeps every row.
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String sql = """
                SELECT e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled
                FROM {{schema}}.Events AS e
                INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
                WHERE t.Seats >= 4
                """;
        return em.unwrap(Session.class).createNativeQuery(sql, Event.class);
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
                where e.startsAt >= :mayStart and e.startsAt < :juneStart
                """;
        return em.createQuery(jpql)
                .setParameter("mayStart", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("juneStart", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.eventId, e.title
from Event e
where e.startsAt >= :mayStart and e.startsAt < :juneStart
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    // COUNT(*) is an int in T-SQL; the cast keeps that type instead of Long.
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

    // The first ticket of an event by (soldAt, ticketId) is the one that no
    // other ticket of the same event precedes in that order.
    public static Query findFirstSalePerEvent(EntityManager em) {
        String jpql = """
                select e.eventId, t.ticketId
                from Event e
                inner join Ticket t on t.eventId = e.eventId
                where not exists (
                    select p.ticketId
                    from Ticket p
                    where p.eventId = t.eventId
                      and (p.soldAt < t.soldAt
                           or (p.soldAt = t.soldAt and p.ticketId < t.ticketId))
                )
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
select e.eventId, t.ticketId
from Event e
inner join Ticket t on t.eventId = e.eventId
where not exists (
    select p.ticketId
    from Ticket p
    where p.eventId = t.eventId
      and (p.soldAt < t.soldAt
           or (p.soldAt = t.soldAt and p.ticketId < t.ticketId))
)
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Agent system prompt supplied by the interface (Claude Agent SDK instructions, including a note on writing speed for time estimates); not used for the translation",
    "Environment details supplied by the interface (working directory, operating system, shell, current date, model name); used only to name the model in this report",
    "The user's account e-mail address supplied by the interface; ignored",
    "The previous answer to this task and the result of its check, both contained in the message; used to correct findEventsWithGroupBookings"
  ],
  "assumptions": [
    "I neither compiled nor ran this version of the code; it is written from knowledge of Hibernate ORM 7 and SQL Server and from the check result given in the message.",
    "The package is BoxOffice, the namespace of the input. Query classes keep their source names (for example FindMayEventsQuery), so each Java file is named after its class; the .jpql and .sql files carry the name of the query.",
    "Properties and methods use Java spelling with a lower-case first letter (VenueId becomes venueId with getVenueId/setVenueId). The boolean properties IsActive and IsCancelled become isActive and isCancelled, with the accessors getIsActive/setIsActive and getIsCancelled/setIsCancelled.",
    "Foreign keys stay scalar properties as in the input; no associations were added, and JPQL queries join entities with an explicit ON condition.",
    "DateTime is mapped to java.time.LocalDateTime, decimal to java.math.BigDecimal and int? to Integer. NVARCHAR columns are marked @Nationalized and CHAR(2) is mapped with the JDBC type CHAR.",
    "findTicketsSoldAt is native SQL: Dapper sends a DateTime as datetime, while the JDBC driver sends datetime2, which at compatibility level 160 does not equal a DATETIME value with a fraction such as .003 or .007. JPQL has no cast to the datetime type, so the parameter is cast in T-SQL.",
    "findMembersFromPilsen binds the constant city as a parameter named city, set inside the method, so that it reaches the server as Unicode, as the N'' literal of the source does. The method takes no additional argument.",
    "findMayEvents binds the two constant date limits as LocalDateTime parameters named mayStart and juneStart, set inside the method. The method takes no additional argument.",
    "findEventsWithGroupBookings returns an event once per matching ticket, as the source does. The check gave no cause for the difference; I attribute it to Hibernate removing repeated entity references from the result list of a JPQL query that selects a single entity over a join. The query is therefore native SQL with Event as its result class, which keeps every row; repeated rows are the same entity instance.",
    "findEventsWithGroupBookings unwraps the Hibernate Session from the EntityManager, because its createNativeQuery returns a typed query without an unchecked cast. The columns of e.* are written out by name.",
    "findLargestBookings uses the HQL clause 'fetch first 3 rows with ties'. The order among rows with equal seats is undefined in the source and stays so.",
    "countOpenEventsByVenue casts the count to Integer because COUNT(*) is an int in T-SQL and Hibernate would return a Long. The column alias Events is omitted because rows are read by position.",
    "findFirstSalePerEvent replaces CROSS APPLY with TOP (1) by a join with NOT EXISTS over the same order (SoldAt, TicketId). The two are equivalent because SoldAt is NOT NULL and TicketId is the primary key; events without tickets are left out in both.",
    "Where the source has no ORDER BY, the translation has none, and the rows are assumed to be compared without regard to order."
  ]
}
```