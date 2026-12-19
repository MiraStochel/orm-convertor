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
    @Column(name = "City", nullable = true, length = 60)
    private String city;

    @Column(name = "Country", nullable = true, length = 2, columnDefinition = "char(2)")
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

    public boolean isActive() {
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

    public boolean isCancelled() {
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

    @Column(name = "MemberId", nullable = true)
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

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        String jpql = "SELECT t.ticketId, t.seats FROM Ticket t WHERE t.soldAt = :soldAt";
        Query query = em.createQuery(jpql);
        query.setParameter("soldAt", soldAt);
        return query;
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```
SELECT t.ticketId, t.seats FROM Ticket t WHERE t.soldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query findMembersFromPilsen(EntityManager em) {
        String jpql = "SELECT m.memberId, m.fullName FROM Member m WHERE m.city = :city";
        Query query = em.createQuery(jpql);
        query.setParameter("city", "Plze\u0148");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
SELECT m.memberId, m.fullName FROM Member m WHERE m.city = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String jpql = "SELECT e FROM Event e JOIN Ticket t ON t.eventId = e.eventId WHERE t.seats >= 4";
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
SELECT e FROM Event e JOIN Ticket t ON t.eventId = e.eventId WHERE t.seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    public static Query findLargestBookings(EntityManager em) {
        String jpql = "SELECT t.ticketId, t.seats FROM Ticket t ORDER BY t.seats DESC FETCH FIRST 3 ROWS WITH TIES";
        return em.createQuery(jpql);
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```
SELECT t.ticketId, t.seats FROM Ticket t ORDER BY t.seats DESC FETCH FIRST 3 ROWS WITH TIES
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindMayEventsQuery {

    public static Query findMayEvents(EntityManager em) {
        String jpql = "SELECT e.eventId, e.title FROM Event e WHERE e.startsAt >= :from AND e.startsAt < :to";
        Query query = em.createQuery(jpql);
        query.setParameter("from", LocalDateTime.of(2025, 5, 1, 0, 0, 0));
        query.setParameter("to", LocalDateTime.of(2025, 6, 1, 0, 0, 0));
        return query;
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
SELECT e.eventId, e.title FROM Event e WHERE e.startsAt >= :from AND e.startsAt < :to
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query countOpenEventsByVenue(EntityManager em) {
        String jpql = "SELECT e.venueId, CAST(COUNT(*) AS Integer) FROM Event e WHERE e.isCancelled = false GROUP BY e.venueId";
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
SELECT e.venueId, CAST(COUNT(*) AS Integer) FROM Event e WHERE e.isCancelled = false GROUP BY e.venueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    public static Query findFirstSalePerEvent(EntityManager em) {
        String jpql = "SELECT e.eventId, t.ticketId FROM Event e JOIN Ticket t ON t.eventId = e.eventId "
                + "WHERE NOT EXISTS (SELECT 1 FROM Ticket t2 WHERE t2.eventId = e.eventId "
                + "AND (t2.soldAt < t.soldAt OR (t2.soldAt = t.soldAt AND t2.ticketId < t.ticketId)))";
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```
SELECT e.eventId, t.ticketId FROM Event e JOIN Ticket t ON t.eventId = e.eventId WHERE NOT EXISTS (SELECT 1 FROM Ticket t2 WHERE t2.eventId = e.eventId AND (t2.soldAt < t.soldAt OR (t2.soldAt = t.soldAt AND t2.ticketId < t.ticketId)))
```

REPORT:
```json
{
  "model": "Claude (Anthropic), Claude Opus 4.5-class model; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is BoxOffice, the namespace of the input, not the example name Shop.",
    "Java files are named after the input classes (e.g. FindTicketsSoldAtQuery.java); the methods are lower-camel-case (findTicketsSoldAt); the JPQL files carry the source method name (FindTicketsSoldAt.jpql).",
    "Entity fields are camelCase (eventId, isCancelled) with standard getters and setters; for boolean fields getIsX, isX and setIsX are all provided. Field access is used because @Id sits on the fields.",
    "DateTime maps to java.time.LocalDateTime, and the soldAt parameter of findTicketsSoldAt is a LocalDateTime. Ticket.soldAt and Member.joinedAt are DATETIME columns. Event.startsAt is declared datetime2(0) via columnDefinition, which is only used for DDL.",
    "NVARCHAR columns carry @Nationalized so that bound strings are sent as nvarchar.",
    "FindMembersFromPilsen binds 'Plzeň' as a named parameter set inside the method rather than writing it as a JPQL literal. Hibernate emits non-N string literals, which could lose the character ň on SQL Server. The .jpql file therefore contains :city.",
    "FindMayEvents binds its two date boundaries (2025-05-01 and 2025-06-01) as parameters set inside the method. The .jpql file therefore contains :from and :to.",
    "TOP (3) WITH TIES is written as HQL FETCH FIRST 3 ROWS WITH TIES, which the SQL Server dialect renders as TOP (3) WITH TIES.",
    "COUNT(*) is cast to Integer so the value type matches the int Dapper returns.",
    "CROSS APPLY with TOP (1) ordered by SoldAt, TicketId is rewritten as an entity join on Ticket with a NOT EXISTS check for an earlier ticket of the same event, ordered by (soldAt, ticketId). This returns the same rows because TicketId is unique. Events without tickets are dropped, as with CROSS APPLY.",
    "FindEventsWithGroupBookings keeps one row per qualifying ticket, with no DISTINCT, as the input's inner join does.",
    "No associations are mapped; foreign key columns are plain scalar fields, as in the input. Joins use entity joins with ON.",
    "No tool, source or extra context was used."
  ]
}
```