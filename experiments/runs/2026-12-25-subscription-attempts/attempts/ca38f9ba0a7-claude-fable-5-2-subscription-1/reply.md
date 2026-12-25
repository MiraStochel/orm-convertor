FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Venue")
@Table(name = "Venues", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Venue {

    @Id
    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Nationalized
    @Column(name = "City", nullable = false, length = 60)
    private String City;

    public Venue() {
    }

    public int getVenueId() {
        return this.VenueId;
    }

    public void setVenueId(int value) {
        this.VenueId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }
}
```

FILE: Member.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Member")
@Table(name = "Members", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private int MemberId;

    @Nationalized
    @Column(name = "FullName", nullable = false, length = 100)
    private String FullName;

    @Nationalized
    @Column(name = "City", nullable = true, length = 60)
    private String City;

    @Column(name = "Country", nullable = true, length = 2, columnDefinition = "CHAR(2)")
    private String Country;

    @Column(name = "JoinedAt", nullable = false, columnDefinition = "DATETIME")
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public Member() {
    }

    public int getMemberId() {
        return this.MemberId;
    }

    public void setMemberId(int value) {
        this.MemberId = value;
    }

    public String getFullName() {
        return this.FullName;
    }

    public void setFullName(String value) {
        this.FullName = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public LocalDateTime getJoinedAt() {
        return this.JoinedAt;
    }

    public void setJoinedAt(LocalDateTime value) {
        this.JoinedAt = value;
    }

    public boolean getIsActive() {
        return this.IsActive;
    }

    public void setIsActive(boolean value) {
        this.IsActive = value;
    }
}
```

FILE: Event.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Event")
@Table(name = "Events", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 200)
    private String Title;

    @Column(name = "StartsAt", nullable = false, columnDefinition = "DATETIME2(0)")
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Event() {
    }

    public Event(Integer EventId, Integer VenueId, String Title, LocalDateTime StartsAt, Integer Capacity, Boolean IsCancelled) {
        this.EventId = EventId;
        this.VenueId = VenueId;
        this.Title = Title;
        this.StartsAt = StartsAt;
        this.Capacity = Capacity;
        this.IsCancelled = IsCancelled;
    }

    public int getEventId() {
        return this.EventId;
    }

    public void setEventId(int value) {
        this.EventId = value;
    }

    public int getVenueId() {
        return this.VenueId;
    }

    public void setVenueId(int value) {
        this.VenueId = value;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public LocalDateTime getStartsAt() {
        return this.StartsAt;
    }

    public void setStartsAt(LocalDateTime value) {
        this.StartsAt = value;
    }

    public int getCapacity() {
        return this.Capacity;
    }

    public void setCapacity(int value) {
        this.Capacity = value;
    }

    public boolean getIsCancelled() {
        return this.IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }
}
```

FILE: Ticket.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity(name = "Ticket")
@Table(name = "Tickets", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Ticket {

    @Id
    @Column(name = "TicketId", nullable = false)
    private int TicketId;

    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "MemberId", nullable = true)
    private Integer MemberId;

    @Column(name = "Seats", nullable = false)
    private int Seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    @Column(name = "SoldAt", nullable = false, columnDefinition = "DATETIME")
    private LocalDateTime SoldAt;

    public Ticket() {
    }

    public int getTicketId() {
        return this.TicketId;
    }

    public void setTicketId(int value) {
        this.TicketId = value;
    }

    public int getEventId() {
        return this.EventId;
    }

    public void setEventId(int value) {
        this.EventId = value;
    }

    public Integer getMemberId() {
        return this.MemberId;
    }

    public void setMemberId(Integer value) {
        this.MemberId = value;
    }

    public int getSeats() {
        return this.Seats;
    }

    public void setSeats(int value) {
        this.Seats = value;
    }

    public BigDecimal getPrice() {
        return this.Price;
    }

    public void setPrice(BigDecimal value) {
        this.Price = value;
    }

    public LocalDateTime getSoldAt() {
        return this.SoldAt;
    }

    public void setSoldAt(LocalDateTime value) {
        this.SoldAt = value;
    }
}
```

FILE: FindTicketsSoldAt.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAt {

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        String sql = "SELECT t.TicketId, t.Seats "
                + "FROM {{schema}}.Tickets AS t "
                + "WHERE t.SoldAt = CAST(:soldAt AS DATETIME)";
        Query query = em.createNativeQuery(sql);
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

FILE: FindMembersFromPilsen.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsen {

    public static Query findMembersFromPilsen(EntityManager em) {
        String jpql = "select m.MemberId, m.FullName "
                + "from Member m "
                + "where m.City = :city";
        Query query = em.createQuery(jpql);
        query.setParameter("city", "Plze\u0148");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
select m.MemberId, m.FullName
from Member m
where m.City = :city
```

FILE: FindEventsWithGroupBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookings {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String jpql = "select new BoxOffice.Event(e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled) "
                + "from Event e "
                + "inner join Ticket t on t.EventId = e.EventId "
                + "where t.Seats >= 4";
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select new BoxOffice.Event(e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled)
from Event e
inner join Ticket t on t.EventId = e.EventId
where t.Seats >= 4
```

FILE: FindLargestBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookings {

    public static Query findLargestBookings(EntityManager em) {
        String jpql = "select t.TicketId, t.Seats "
                + "from Ticket t "
                + "order by t.Seats desc "
                + "fetch first 3 rows with ties";
        return em.createQuery(jpql);
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```
select t.TicketId, t.Seats
from Ticket t
order by t.Seats desc
fetch first 3 rows with ties
```

FILE: FindMayEvents.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEvents {

    public static Query findMayEvents(EntityManager em) {
        String jpql = "select e.EventId, e.Title "
                + "from Event e "
                + "where e.StartsAt >= {ts '2025-05-01 00:00:00'} "
                + "and e.StartsAt < {ts '2025-06-01 00:00:00'}";
        return em.createQuery(jpql);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
select e.EventId, e.Title
from Event e
where e.StartsAt >= {ts '2025-05-01 00:00:00'}
and e.StartsAt < {ts '2025-06-01 00:00:00'}
```

FILE: CountOpenEventsByVenue.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenue {

    public static Query countOpenEventsByVenue(EntityManager em) {
        String jpql = "select e.VenueId, cast(count(*) as Integer) as Events "
                + "from Event e "
                + "where e.IsCancelled = false "
                + "group by e.VenueId";
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
select e.VenueId, cast(count(*) as Integer) as Events
from Event e
where e.IsCancelled = false
group by e.VenueId
```

FILE: FindFirstSalePerEvent.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEvent {

    public static Query findFirstSalePerEvent(EntityManager em) {
        String jpql = "select e.EventId, x.TicketId "
                + "from Event e "
                + "join lateral ("
                + "select t.TicketId as TicketId "
                + "from Ticket t "
                + "where t.EventId = e.EventId "
                + "order by t.SoldAt, t.TicketId "
                + "fetch first 1 rows only"
                + ") x";
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```
select e.EventId, x.TicketId
from Event e
join lateral (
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached an account context entry (the user's e-mail address); it was ignored and not used.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7 and SQL Server behaviour only.",
    "The package is the namespace of the input, so every file uses 'package BoxOffice;' and the constructor expression names the class as BoxOffice.Event.",
    "Entities use field access and keep the Pascal-case property names of the input as attribute names (e.EventId, t.Seats, ...); accessors are getX/setX, and boolean properties use getIsCancelled/getIsActive.",
    "C# DateTime is mapped to java.time.LocalDateTime, decimal to java.math.BigDecimal, int to int, int? to Integer, bool to boolean; the parameter soldAt is a java.time.LocalDateTime.",
    "Foreign keys stay plain basic columns (VenueId, EventId, MemberId) as in the input classes; no associations are mapped.",
    "Query classes are named after the source file (FindTicketsSoldAt, ...) and the static method is the source method name in lower camel case (findTicketsSoldAt, ...).",
    "FindTicketsSoldAt is native SQL: Dapper sends the DateTime as a datetime parameter, while Hibernate and the JDBC driver send datetime2(7), and a datetime column compared with a datetime2 value at compatibility level 160 misses rows whose milliseconds end in 3 or 7. CAST(:soldAt AS DATETIME) restores the datetime-to-datetime comparison. HQL cannot cast to datetime, so this query has a .sql file and no .jpql file.",
    "FindMembersFromPilsen binds the constant N'Plzeň' as an internal parameter named city, set inside the method to Plze\\u0148 (the n with caron is assumed to be the precomposed character U+0148). A plain HQL string literal could be rendered without the N prefix and would lose the caron under code page 1252; the driver sends the parameter as nvarchar.",
    "FindEventsWithGroupBookings uses a constructor expression (select new BoxOffice.Event(...)) so that one Event is returned per joined ticket row, as in the source. Selecting the entity itself would let Hibernate remove repeated instances of the same Event in memory. The returned Event objects are therefore new, unmanaged instances carrying all six column values.",
    "FindLargestBookings relies on HQL 'fetch first 3 rows with ties', which the SQL Server dialect renders as TOP (3) WITH TIES.",
    "FindMayEvents uses JDBC timestamp escape literals for 2025-05-01 00:00:00 and 2025-06-01 00:00:00, which is what the source strings convert to when compared with the datetime2(0) column; process and server run in UTC.",
    "CountOpenEventsByVenue casts count(*) to Integer because T-SQL COUNT(*) is int and Dapper returns Int32, while HQL count returns Long; IsCancelled = 0 is written as IsCancelled = false.",
    "FindFirstSalePerEvent relies on the HQL lateral join, which the SQL Server dialect renders as CROSS APPLY with TOP (1) and the same ORDER BY.",
    "No query adds an ORDER BY the source does not have, so row order is as unspecified as in the source and the caller is assumed to compare rows regardless of order where the source has no total order.",
    "columnDefinition and @Nationalized only document the column types (CHAR(2), DATETIME, DATETIME2(0), NVARCHAR); no schema is generated or validated."
  ]
}
```