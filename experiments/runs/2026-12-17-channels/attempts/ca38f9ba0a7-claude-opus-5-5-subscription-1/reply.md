FILE: Venue.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAtQuery {

    private static final String SQL = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
            """;

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        Query query = em.createNativeQuery(SQL);
        query.setParameter("soldAt", soldAt);
        return query;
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    private static final String JPQL = """
            select m.memberId, m.fullName
            from Member m
            where m.city = :city
            """;

    public static Query findMembersFromPilsen(EntityManager em) {
        Query query = em.createQuery(JPQL);
        query.setParameter("city", "Plz\u0148");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```sql
select m.memberId, m.fullName
from Member m
where m.city = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package Shop;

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
```sql
select e
from Event e
join Ticket t on t.eventId = e.eventId
where t.seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package Shop;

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
```sql
select t.ticketId, t.seats
from Ticket t
order by t.seats desc
fetch first 3 rows with ties
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindMayEventsQuery {

    private static final String JPQL = """
            select e.eventId, e.title
            from Event e
            where e.startsAt >= :startsFrom and e.startsAt < :startsTo
            """;

    public static Query findMayEvents(EntityManager em) {
        Query query = em.createQuery(JPQL);
        query.setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0, 0));
        query.setParameter("startsTo", LocalDateTime.of(2025, 6, 1, 0, 0, 0));
        return query;
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```sql
select e.eventId, e.title
from Event e
where e.startsAt >= :startsFrom and e.startsAt < :startsTo
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package Shop;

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
```sql
select e.venueId, cast(count(*) as Integer)
from Event e
where e.isCancelled = false
group by e.venueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    private static final String JPQL = """
            select e.eventId, t.ticketId
            from Event e
            join Ticket t on t.eventId = e.eventId
            where not exists (
                select t2.ticketId
                from Ticket t2
                where t2.eventId = e.eventId
                  and (t2.soldAt < t.soldAt
                       or (t2.soldAt = t.soldAt and t2.ticketId < t.ticketId))
            )
            """;

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```sql
select e.eventId, t.ticketId
from Event e
join Ticket t on t.eventId = e.eventId
where not exists (
    select t2.ticketId
    from Ticket t2
    where t2.eventId = e.eventId
      and (t2.soldAt < t.soldAt
           or (t2.soldAt = t.soldAt and t2.ticketId < t.ticketId))
)
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically supplied a 'userEmail' context block containing the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory C:\\exp-client, Windows 11 platform/shell details, current date, model identity); it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "The package is 'Shop' as literally specified in the task, although the input namespace is 'BoxOffice'; all files use 'package Shop;'.",
    "Query classes keep the input class names (FindTicketsSoldAtQuery, ...) and their files are named after them; methods are camelCase (findTicketsSoldAt, ...) as in the caller description; JPQL/SQL files use the PascalCase query name (FindTicketsSoldAt.jpql, ...).",
    "Entity fields use Java camelCase spelling of the C# properties (EventId -> eventId with getEventId/setEventId; IsCancelled -> isCancelled with getIsCancelled/setIsCancelled).",
    "No associations are mapped; foreign keys stay plain columns (int/Integer) exactly as in the Dapper classes.",
    "DATETIME and DATETIME2(0) columns map to java.time.LocalDateTime; DECIMAL(10,2) maps to BigDecimal; NVARCHAR columns are marked @Nationalized so string parameters are bound as NVARCHAR.",
    "FindTicketsSoldAt is written as native SQL with CAST(:soldAt AS DATETIME): Dapper sends DateTime as a DATETIME parameter, while Hibernate/mssql-jdbc would send DATETIME2, which on SQL Server 2016+ compares DATETIME values with fractional 1/300 s parts exactly and could miss rows. For this native query only the SqlQuery file is given, no JpqlQuery file.",
    "FindMembersFromPilsen binds 'Plzeň' as an internal NVARCHAR parameter (written as \\u0148 escape in Java) instead of a literal, to keep the Unicode comparison of N'Plzeň'.",
    "FindMayEvents binds the date bounds 2025-05-01 00:00 and 2025-06-01 00:00 as LocalDateTime parameters, equivalent to the implicit conversion of the string literals to DATETIME2.",
    "COUNT(*) is cast to Integer so the value type matches SQL Server's INT result of COUNT(*).",
    "FindLargestBookings uses HQL 'fetch first 3 rows with ties', which Hibernate renders as TOP ... WITH TIES (or an equivalent emulation) on SQL Server.",
    "FindFirstSalePerEvent replaces CROSS APPLY TOP(1) with an equivalent NOT EXISTS formulation (earliest SoldAt, ties broken by the unique TicketId); events without tickets are excluded as in CROSS APPLY.",
    "findEventsWithGroupBookings keeps the duplicates of the source join (one Event per matching ticket); Hibernate does not deduplicate entity results without collection fetches.",
    "Row order is not significant for queries without a deterministic ORDER BY, as in the source."
  ]
}
```