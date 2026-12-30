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
    private Integer venueId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "City", nullable = false, length = 60)
    private String city;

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

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private Integer memberId;

    @Column(name = "FullName", nullable = false, length = 100)
    private String fullName;

    @Column(name = "City", length = 60)
    private String city;

    @Column(name = "Country", length = 2)
    private String country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime joinedAt;

    @Column(name = "IsActive", nullable = false)
    private Boolean isActive;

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

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private Integer eventId;

    @Column(name = "VenueId", nullable = false)
    private Integer venueId;

    @Column(name = "Title", nullable = false, length = 200)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private Integer capacity;

    @Column(name = "IsCancelled", nullable = false)
    private Boolean isCancelled;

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

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createNativeQuery(
                "SELECT t.TicketId, t.Seats\n"
                + "FROM {{schema}}.Tickets AS t\n"
                + "WHERE t.SoldAt = CAST(:soldAt AS DATETIME)")
                .setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```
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

    public static Query FindMembersFromPilsen(EntityManager em) {
        return em.createQuery("SELECT m.memberId, m.fullName FROM Member m WHERE m.city = :city")
                .setParameter("city", "Plzeň");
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
import jakarta.persistence.Query;

public class FindEventsWithGroupBookingsQuery {

    public static Query FindEventsWithGroupBookings(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.*\n"
                + "FROM {{schema}}.Events AS e\n"
                + "INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId\n"
                + "WHERE t.Seats >= 4", Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.sql | SqlQuery
```
SELECT e.*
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

    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery(
                "SELECT TOP (3) WITH TIES t.TicketId, t.Seats\n"
                + "FROM {{schema}}.Tickets AS t\n"
                + "ORDER BY t.Seats DESC");
    }
}
```

FILE: FindLargestBookings.sql | SqlQuery
```
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
ORDER BY t.Seats DESC
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindMayEventsQuery {

    public static Query FindMayEvents(EntityManager em) {
        return em.createQuery(
                "SELECT e.eventId, e.title FROM Event e WHERE e.startsAt >= :from AND e.startsAt < :to")
                .setParameter("from", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("to", LocalDateTime.of(2025, 6, 1, 0, 0));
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

    public static Query CountOpenEventsByVenue(EntityManager em) {
        return em.createQuery(
                "SELECT e.venueId, COUNT(e.eventId) FROM Event e WHERE e.isCancelled = false GROUP BY e.venueId");
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
SELECT e.venueId, COUNT(e.eventId) FROM Event e WHERE e.isCancelled = false GROUP BY e.venueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    public static Query FindFirstSalePerEvent(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.EventId, x.TicketId\n"
                + "FROM {{schema}}.Events AS e\n"
                + "CROSS APPLY (\n"
                + "    SELECT TOP (1) t.TicketId\n"
                + "    FROM {{schema}}.Tickets AS t\n"
                + "    WHERE t.EventId = e.EventId\n"
                + "    ORDER BY t.SoldAt, t.TicketId\n"
                + ") AS x");
    }
}
```

FILE: FindFirstSalePerEvent.sql | SqlQuery
```
SELECT e.EventId, x.TicketId
FROM {{schema}}.Events AS e
CROSS APPLY (
    SELECT TOP (1) t.TicketId
    FROM {{schema}}.Tickets AS t
    WHERE t.EventId = e.EventId
    ORDER BY t.SoldAt, t.TicketId
) AS x
```

REPORT:
```json
{
  "model": "claude-sonnet-4",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is taken from the namespace of the input: BoxOffice (the prompt's 'package Shop;' is read as an example of the form, not as a name to use).",
    "Each query class keeps the class name of the input (FindTicketsSoldAtQuery, FindMembersFromPilsenQuery, ...), so the query files are named after those classes; the JPQL files are named after the query methods.",
    "JPQL paths use the Java attribute names in camelCase (ticketId, soldAt, ...) as Hibernate requires, while the database column names stay exactly as in the input through @Column.",
    "DATETIME and DATETIME2 columns are mapped as java.time.LocalDateTime; BIT as Boolean; INT as Integer; NVARCHAR/CHAR as String; DECIMAL(10,2) as BigDecimal.",
    "FindTicketsSoldAt is native SQL because the parameter has to be rounded the way SQL Server rounds a datetime parameter: the parameter is bound as CAST(:soldAt AS DATETIME). Without that cast the driver sends a datetime2 value whose fractional seconds do not equal the stored, rounded datetime, and the query returned different rows.",
    "FindEventsWithGroupBookings is native SQL mapped to the Event entity: a JPQL join over Ticket collapses the repeated Event rows that the source INNER JOIN produces (Hibernate returns one instance per event), while the source returns one row per qualifying ticket.",
    "FindLargestBookings (TOP (3) WITH TIES) and FindFirstSalePerEvent (CROSS APPLY) have no JPQL equivalent, so they are native SQL kept as the original T-SQL.",
    "The date bounds of FindMayEvents and the city literal of FindMembersFromPilsen are bound as query parameters inside the method rather than written as literals in the JPQL text.",
    "The entities carry no association mappings; the joins of the input are expressed on the scalar key columns, so no property beyond those of the input is added."
  ]
}
```