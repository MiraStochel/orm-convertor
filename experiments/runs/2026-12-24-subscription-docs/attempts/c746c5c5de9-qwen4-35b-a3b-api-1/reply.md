FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.Venues")
public class Venue {

    @Id
    @Column(name = "venueid")
    private int venueId;

    @Column(name = "name")
    private String name;

    @Column(name = "city")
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
@Table(name = "{{schema}}.Members")
public class Member {

    @Id
    @Column(name = "memberid")
    private int memberId;

    @Column(name = "fullname")
    private String fullName;

    @Column(name = "city")
    private String city;

    @Column(name = "country")
    private String country;

    @Column(name = "joinedat")
    private LocalDateTime joinedAt;

    @Column(name = "isactive")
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
@Table(name = "{{schema}}.Events")
public class Event {

    @Id
    @Column(name = "eventid")
    private int eventId;

    @Column(name = "venueid")
    private int venueId;

    @Column(name = "title")
    private String title;

    @Column(name = "startsat")
    private LocalDateTime startsAt;

    @Column(name = "capacity")
    private int capacity;

    @Column(name = "iscancelled")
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
@Table(name = "{{schema}}.Tickets")
public class Ticket {

    @Id
    @Column(name = "ticketid")
    private int ticketId;

    @Column(name = "eventid")
    private int eventId;

    @Column(name = "memberid")
    private Integer memberId;

    @Column(name = "seats")
    private int seats;

    @Column(name = "price")
    private BigDecimal price;

    @Column(name = "soldat")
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

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        Query query = em.createQuery(
                "select t.ticketId, t.seats from Ticket as t where t.soldAt = :soldAt");
        query.setParameter("soldAt", soldAt);
        return query;
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```
select t.ticketId, t.seats
from Ticket as t
where t.soldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        Query query = em.createQuery(
                "select m.memberId, m.fullName from Member as m where m.city = :city");
        query.setParameter("city", "Plze\u0148");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
select m.memberId, m.fullName
from Member as m
where m.city = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "select e from Event as e, Ticket as t "
                        + "where t.eventId = e.eventId and t.seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e
from Event as e, Ticket as t
where t.eventId = e.eventId
  and t.seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery(
                "SELECT TOP (3) WITH TIES t.TicketId, t.Seats "
                        + "FROM {{schema}}.Tickets AS t "
                        + "ORDER BY t.Seats DESC");
    }
}
```

FILE: FindLargestBookings.sql | SqlQuery
```sql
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
        Query query = em.createQuery(
                "select e.eventId, e.title from Event as e "
                        + "where e.startsAt >= :fromDate and e.startsAt < :toDate");
        query.setParameter("fromDate", LocalDateTime.of(2025, 5, 1, 0, 0, 0));
        query.setParameter("toDate", LocalDateTime.of(2025, 6, 1, 0, 0, 0));
        return query;
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
select e.eventId, e.title
from Event as e
where e.startsAt >= :fromDate
  and e.startsAt < :toDate
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        return em.createQuery(
                "select e.venueId, count(e) from Event as e "
                        + "where e.isCancelled = false "
                        + "group by e.venueId");
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
select e.venueId, count(e)
from Event as e
where e.isCancelled = false
group by e.venueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    public static Query FindFirstSalePerEvent(EntityManager em) {
        return em.createQuery(
                "select e.eventId, x.ticketId "
                        + "from Event as e "
                        + "join lateral (select t.ticketId as ticketId "
                        + "              from Ticket as t "
                        + "              where t.eventId = e.eventId "
                        + "              order by t.soldAt, t.ticketId "
                        + "              limit 1) as x");
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```
select e.eventId, x.ticketId
from Event as e
join lateral (select t.ticketId as ticketId
              from Ticket as t
              where t.eventId = e.eventId
              order by t.soldAt, t.ticketId
              limit 1) as x
```

REPORT:

```json
{
  "model": "Claude (Anthropic), answering through the assistant interface that delivered this task",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the answer uses the input namespace, `BoxOffice`, in place of the literal `Shop` shown in the instructions ('the namespace of the input where it has one').",
    "Class, method and query-parameter names are kept verbatim from the input (class `FindTicketsSoldAtQuery`, method `FindTicketsSoldAt`, parameter `soldAt`), even though they start with an upper-case letter; Java does not require a different spelling. The JPQL files are named after the method names (`FindTicketsSoldAt.jpql`), the SQL file after the method that runs it natively (`FindLargestBookings.sql`).",
    "Java fields are camelCase (`eventId`, `fullName`, `isActive`, …) and every accessor is named after the C# property (`getEventId()`, `getFullName()`, `getIsActive()`, …), so a caller reading bean properties sees the input's names.",
    "Column names are written lower case in `@Column` (`venueid`, `eventid`, `soldat`, …). The caller uses Hibernate's default physical naming strategy, which lowercases names and inserts underscores at camel-case boundaries; an all-lower case single-word name is left untouched, and because the database collation is SQL_Latin1_General_CP1_CI_AS (case-insensitive) `venueid` still resolves to the real column `VenueId`. The native SQL keeps the exact input spelling.",
    "`{{schema}}` is written verbatim in every `@Table` name and in the native SQL; nothing quotes it, assuming the replacement is a plain schema identifier.",
    "Type choices: INT -> int (nullable MEMBER_ID -> Integer), NVARCHAR/CHAR -> String, BIT -> primitive boolean, DECIMAL(10,2) -> BigDecimal, DATETIME/DATETIME2 -> LocalDateTime (no time zone; the process and server run in UTC).",
    "FindEventsWithGroupBookings keeps the multiplicity of the source INNER JOIN (one row per matching ticket, so an event with two group tickets appears twice) by using a comma join plus the ON predicate, which is the classic HQL form and needs no association mapping.",
    "FindFirstSalePerEvent translates CROSS APPLY as an HQL lateral join (`join lateral (...) as x`) with the correlated `limit 1`, as documented for this Hibernate version.",
    "FindLargestBookings is native SQL because HQL/JPA has no equivalent of `TOP (3) WITH TIES`; the statement is byte-for-byte the source statement with the schema placeholder.",
    "FindMembersFromPilsen binds the city as a query parameter (set inside the method to `Plzeň`, written as the escape \\u0148 so that the file compiles under any source encoding). A HQL string literal would be inlined into the SQL text without the `N` prefix and SQL Server, on a code-page-1252 collation, would turn `ň` into `?`; a bound string is sent as NVARCHAR by the driver. The method signature is unchanged because the source method has no parameters.",
    "FindMayEvents likewise binds the two bounds as parameters set inside the method (LocalDateTime 2025-05-01T00:00 and 2025-06-01T00:00), which is exactly what the source's T-SQL literals '2025-05-01' and '2025-06-01' are converted to; this avoids relying on HQL date-literal syntax.",
    "count(e) is left as the JPQL aggregate, so its projection element is a Long although Dapper's COUNT(*) yields an int; no cast was added.",
    "The tables already exist; no DDL, persistence.xml, or configuration is produced, and no query is executed by the translated methods."
  ]
}
```