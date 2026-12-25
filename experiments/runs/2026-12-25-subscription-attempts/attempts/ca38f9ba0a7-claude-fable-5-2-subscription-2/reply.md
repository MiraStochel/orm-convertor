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
        return VenueId;
    }

    public void setVenueId(int value) {
        this.VenueId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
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
    private int MemberId;

    @Nationalized
    @Column(name = "FullName", nullable = false, length = 100)
    private String FullName;

    @Nationalized
    @Column(name = "City", nullable = true, length = 60)
    private String City;

    @Column(name = "Country", nullable = true, length = 2, columnDefinition = "char(2)")
    private String Country;

    @Column(name = "JoinedAt", nullable = false, columnDefinition = "datetime")
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public Member() {
    }

    public int getMemberId() {
        return MemberId;
    }

    public void setMemberId(int value) {
        this.MemberId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        this.FullName = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime value) {
        this.JoinedAt = value;
    }

    public boolean getIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean value) {
        this.IsActive = value;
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
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 200)
    private String Title;

    @Column(name = "StartsAt", nullable = false, columnDefinition = "datetime2(0)")
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Event() {
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int value) {
        this.EventId = value;
    }

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int value) {
        this.VenueId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime value) {
        this.StartsAt = value;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int value) {
        this.Capacity = value;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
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
    private int TicketId;

    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "MemberId", nullable = true)
    private Integer MemberId;

    @Column(name = "Seats", nullable = false)
    private int Seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    @Column(name = "SoldAt", nullable = false, columnDefinition = "datetime")
    private LocalDateTime SoldAt;

    public Ticket() {
    }

    public int getTicketId() {
        return TicketId;
    }

    public void setTicketId(int value) {
        this.TicketId = value;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int value) {
        this.EventId = value;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer value) {
        this.MemberId = value;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int value) {
        this.Seats = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        this.Price = value;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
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
        String sql = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS datetime)
            """;
        return em.createNativeQuery(sql).setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
WHERE t.SoldAt = CAST(:soldAt AS datetime)
```

FILE: FindMembersFromPilsen.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsen {

    public static Query findMembersFromPilsen(EntityManager em) {
        String jpql = """
            select m.MemberId, m.FullName
            from Member m
            where m.City = :city
            """;
        return em.createQuery(jpql).setParameter("city", "Plze\u0148");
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
        String jpql = """
            select e
            from Event e
            join Ticket t on t.EventId = e.EventId
            where t.Seats >= 4
            """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e
from Event e
join Ticket t on t.EventId = e.EventId
where t.Seats >= 4
```

FILE: FindLargestBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookings {

    public static Query findLargestBookings(EntityManager em) {
        String jpql = """
            select t.TicketId, t.Seats
            from Ticket t
            order by t.Seats desc
            fetch first 3 rows with ties
            """;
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
        String jpql = """
            select e.EventId, e.Title
            from Event e
            where e.StartsAt >= {ts '2025-05-01 00:00:00'}
              and e.StartsAt < {ts '2025-06-01 00:00:00'}
            """;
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
        String jpql = """
            select e.VenueId, cast(count(*) as Integer)
            from Event e
            where e.IsCancelled = false
            group by e.VenueId
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
select e.VenueId, cast(count(*) as Integer)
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
        String jpql = """
            select e.EventId, t.TicketId
            from Event e
            join Ticket t on t.EventId = e.EventId
            where not exists (
                select t2.TicketId
                from Ticket t2
                where t2.EventId = e.EventId
                  and (t2.SoldAt < t.SoldAt
                       or (t2.SoldAt = t.SoldAt and t2.TicketId < t.TicketId))
            )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```
select e.EventId, t.TicketId
from Event e
join Ticket t on t.EventId = e.EventId
where not exists (
    select t2.TicketId
    from Ticket t2
    where t2.EventId = e.EventId
      and (t2.SoldAt < t.SoldAt
           or (t2.SoldAt = t.SoldAt and t2.TicketId < t.TicketId))
)
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt describing the local environment (working directory, platform, shell, OS version, current date, model name). It was ignored for the translation; only the model name is used, in this report.",
    "The interface automatically attached a context note containing the user's email address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 6/7 behaviour and is untested.",
    "Package: the input namespace is BoxOffice, so every file uses 'package BoxOffice;'. I read 'package Shop;' in the task text as a placeholder for the input namespace.",
    "Naming: each query class is named after its source file and query (for example FindTicketsSoldAt, not FindTicketsSoldAtQuery), so that the .java, .jpql and .sql files share one base name. The static method is the query name in lower camel case, as with findEventsWithGroupBookings.",
    "Entity fields keep the exact C# property names (PascalCase) and use field access, so JPQL paths read e.EventId, t.SoldAt and so on. Getters and setters are getX/setX, including for booleans (getIsCancelled, getIsActive).",
    "Foreign keys stay plain scalar columns as in the input classes; no associations are mapped, and joins are written as explicit entity joins with ON.",
    "Type mapping: INT NOT NULL to int, nullable INT to Integer, BIT to boolean, DECIMAL(10,2) to BigDecimal, DATETIME and DATETIME2(0) to java.time.LocalDateTime, NVARCHAR to String with @Nationalized, CHAR(2) to String. The columnDefinition values are informational only, since no DDL is generated.",
    "FindTicketsSoldAt: the C# DateTime parameter is taken as java.time.LocalDateTime and assumed non-null.",
    "FindTicketsSoldAt is native SQL. Dapper sends the parameter as datetime, rounded to 1/300 s. Hibernate with the Microsoft JDBC driver sends datetime2(7), which at compatibility level 160 does not equal datetime column values with milliseconds ending in 3 or 7. I know of no HQL cast that targets datetime, so the SQL uses CAST(:soldAt AS datetime) to reproduce the source comparison. The .sql file holds the statement with Hibernate's named parameter :soldAt, and this query has no .jpql file.",
    "FindMembersFromPilsen: the source literal N'Plze\u0148' is bound as the parameter :city, set inside the method, with no extra method argument. As far as I know, an HQL string literal would be rendered without the N prefix when hibernate.use_nationalized_character_data is off, and would be converted through code page 1252 to 'Plzen'. A bound string is sent as nvarchar, so the comparison matches the source.",
    "FindEventsWithGroupBookings returns one Event per matching ticket, duplicates included, as the SQL inner join does. Hibernate removes duplicate entities only for collection join fetches, and no DISTINCT is added.",
    "FindLargestBookings uses the HQL clause 'fetch first 3 rows with ties', which the SQL Server dialect renders as TOP (3) WITH TIES.",
    "FindMayEvents: the string literals that SQL Server converts implicitly to datetime2 are written as the timestamp literals {ts '2025-05-01 00:00:00'} and {ts '2025-06-01 00:00:00'}, which Hibernate renders as casts to datetime2. The bounds are the same.",
    "CountOpenEventsByVenue: count(*) is cast to Integer so the value has the SQL int type the source returns, where HQL would otherwise return Long. The column alias Events is omitted because rows are read by position. IsCancelled = 0 is written as IsCancelled = false.",
    "FindFirstSalePerEvent: CROSS APPLY with TOP (1) ordered by SoldAt, TicketId is rewritten as a join plus NOT EXISTS, which selects for each event the one ticket that is smallest on (SoldAt, TicketId). It returns the same rows, and events without tickets are excluded. I chose it over HQL 'join lateral' to stay in standard JPQL that I could be sure of without running it.",
    "The source queries have no ORDER BY except FindLargestBookings, so row order is undefined, and I assume the caller compares rows without regard to order.",
    "The schema placeholder {{schema}} appears in the four @Table annotations and in the one native SQL text, unquoted as in the source."
  ]
}
```