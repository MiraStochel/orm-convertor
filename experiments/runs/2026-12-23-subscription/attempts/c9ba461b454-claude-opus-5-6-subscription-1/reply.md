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
    @Column(name = "VenueId")
    private Integer VenueId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "City", nullable = false)
    private String City;

    public Integer getVenueId() {
        return VenueId;
    }

    public void setVenueId(Integer value) {
        VenueId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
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
    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "FullName", nullable = false)
    private String FullName;

    @Column(name = "City")
    private String City;

    @Column(name = "Country")
    private String Country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer value) {
        MemberId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        FullName = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        Country = value;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime value) {
        JoinedAt = value;
    }

    public boolean isIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean value) {
        IsActive = value;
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
    @Column(name = "EventId")
    private Integer EventId;

    @Column(name = "VenueId", nullable = false)
    private Integer VenueId;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Integer getEventId() {
        return EventId;
    }

    public void setEventId(Integer value) {
        EventId = value;
    }

    public Integer getVenueId() {
        return VenueId;
    }

    public void setVenueId(Integer value) {
        VenueId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime value) {
        StartsAt = value;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int value) {
        Capacity = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        IsCancelled = value;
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
    @Column(name = "TicketId")
    private Integer TicketId;

    @Column(name = "EventId", nullable = false)
    private Integer EventId;

    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "Seats", nullable = false)
    private int Seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime SoldAt;

    public Integer getTicketId() {
        return TicketId;
    }

    public void setTicketId(Integer value) {
        TicketId = value;
    }

    public Integer getEventId() {
        return EventId;
    }

    public void setEventId(Integer value) {
        EventId = value;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer value) {
        MemberId = value;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int value) {
        Seats = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        Price = value;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime value) {
        SoldAt = value;
    }
}
```

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public final class FindTicketsSoldAtQuery {

    // The driver sends a LocalDateTime as datetime2; the cast restores the datetime
    // parameter of the source, so that values such as .003 and .007 still match.
    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createNativeQuery(
                "SELECT t.TicketId, t.Seats "
                + "FROM {{schema}}.Tickets AS t "
                + "WHERE t.SoldAt = CAST(:soldAt AS datetime)")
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

public final class FindMembersFromPilsenQuery {

    // Bound as a parameter, which the driver sends as nvarchar: a JPQL literal could be
    // rendered without the N prefix and lose the letter U+0148.
    public static Query findMembersFromPilsen(EntityManager em) {
        return em.createQuery(
                "select m.MemberId as MemberId, m.FullName as FullName "
                + "from Member m "
                + "where m.City = :city")
                .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
select m.MemberId as MemberId, m.FullName as FullName
from Member m
where m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindEventsWithGroupBookingsQuery {

    // Native SQL: the source returns an event once per matching ticket, while Hibernate
    // may remove repeated entities from the result list of a JPQL query with a join.
    @SuppressWarnings("unchecked")
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return (TypedQuery<Event>) em.createNativeQuery(
                "SELECT e.* "
                + "FROM {{schema}}.Events AS e "
                + "INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId "
                + "WHERE t.Seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.sql | SqlQuery
```sql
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

public final class FindLargestBookingsQuery {

    public static Query findLargestBookings(EntityManager em) {
        return em.createQuery(
                "select t.TicketId as TicketId, t.Seats as Seats "
                + "from Ticket t "
                + "order by t.Seats desc "
                + "fetch first 3 rows with ties");
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```jpql
select t.TicketId as TicketId, t.Seats as Seats
from Ticket t
order by t.Seats desc
fetch first 3 rows with ties
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindMayEventsQuery {

    public static Query findMayEvents(EntityManager em) {
        return em.createQuery(
                "select e.EventId as EventId, e.Title as Title "
                + "from Event e "
                + "where e.StartsAt >= local datetime 2025-05-01 00:00:00 "
                + "and e.StartsAt < local datetime 2025-06-01 00:00:00");
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.EventId as EventId, e.Title as Title
from Event e
where e.StartsAt >= local datetime 2025-05-01 00:00:00
and e.StartsAt < local datetime 2025-06-01 00:00:00
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class CountOpenEventsByVenueQuery {

    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createQuery(
                "select e.VenueId as VenueId, count(*) as Events "
                + "from Event e "
                + "where e.IsCancelled = false "
                + "group by e.VenueId");
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
select e.VenueId as VenueId, count(*) as Events
from Event e
where e.IsCancelled = false
group by e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindFirstSalePerEventQuery {

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createQuery(
                "select e.EventId as EventId, x.TicketId as TicketId "
                + "from Event e "
                + "inner join lateral ("
                + "select t.TicketId as TicketId "
                + "from Ticket t "
                + "where t.EventId = e.EventId "
                + "order by t.SoldAt, t.TicketId "
                + "fetch first 1 rows only"
                + ") x");
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
select e.EventId as EventId, x.TicketId as TicketId
from Event e
inner join lateral (
select t.TicketId as TicketId
from Ticket t
where t.EventId = e.EventId
order by t.SoldAt, t.TicketId
fetch first 1 rows only
) x
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address in a system reminder; it was ignored.",
    "The interface supplied environment details (working directory, operating system, shell, current date, model name) and general instructions for the agent; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7 and of the SQL Server JDBC driver.",
    "FindTicketsSoldAt: Dapper sends a DateTime as a datetime parameter, while the JDBC driver sends a LocalDateTime as datetime2. At compatibility level 160 a datetime column compared with datetime2 does not match for most fractional seconds, so the query is native SQL that casts the parameter to datetime. The parameter type is java.time.LocalDateTime.",
    "FindMembersFromPilsen: the literal N'Plzeň' is bound as the parameter city inside the method, because a JPQL literal could be rendered without the N prefix; the driver sends the parameter as nvarchar. The method itself takes no additional parameter. The letter is written as a Unicode escape so that the source does not depend on the file encoding.",
    "FindEventsWithGroupBookings: the source returns an event once for every matching ticket. Hibernate may remove repeated entity references from the result of a JPQL query with a join, so the query is native SQL mapped to Event, which is assumed to keep the repeated rows. The Query returned by createNativeQuery is cast to TypedQuery<Event>, relying on Hibernate's native query object implementing TypedQuery.",
    "FindLargestBookings uses the HQL clause 'fetch first 3 rows with ties', assumed to be rendered as TOP with WITH TIES on SQL Server. The order among equal Seats is undefined, as in the source.",
    "FindMayEvents: the date strings of the source are written as HQL local datetime literals at midnight, the value SQL Server gives them when it converts them for the comparison with datetime2(0).",
    "CountOpenEventsByVenue: count(*) comes back as java.lang.Long where the source returns a 32-bit int; the numeric value is the same, and the caller is assumed to compare the numbers and not their types.",
    "FindFirstSalePerEvent: CROSS APPLY is written as the HQL 'inner join lateral', which Hibernate is assumed to render as cross apply on SQL Server; events without tickets are left out, as in the source.",
    "The two native queries have an SqlQuery file and no JpqlQuery file, since no JPQL text exists for them.",
    "The primary keys are not IDENTITY columns, so they are mapped as assigned identifiers without @GeneratedValue. Foreign keys are mapped as plain columns, as in the source classes, without associations.",
    "The query classes keep the names of the source classes (with the suffix Query), and the methods have the source names in lower camel case, as in the worked example."
  ]
}
```