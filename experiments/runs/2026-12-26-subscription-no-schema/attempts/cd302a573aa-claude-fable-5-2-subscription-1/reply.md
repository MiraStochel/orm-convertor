FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "Venue")
@Table(name = "Venues", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Venue {

    @Id
    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "City", nullable = false)
    private String City;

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity(name = "Member")
@Table(name = "Members", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private int MemberId;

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity(name = "Event")
@Table(name = "Events", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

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

    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "Seats", nullable = false)
    private int Seats;

    @Column(name = "Price", nullable = false)
    private BigDecimal Price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime SoldAt;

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

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAtQuery {

    private static final String SQL = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS datetime)
            """;

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createNativeQuery(SQL).setParameter("soldAt", soldAt);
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
            select m.MemberId, m.FullName
            from Member m
            where m.City = :city
            """;

    public static Query findMembersFromPilsen(EntityManager em) {
        // "Plze\u0148" is the text of the source literal N'Plzeň'; bound as a parameter it reaches
        // the server as nvarchar, exactly like the N'...' literal of the source.
        return em.createQuery(JPQL).setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
select m.MemberId, m.FullName
from Member m
where m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.hibernate.Session;

public class FindEventsWithGroupBookingsQuery {

    private static final String SQL = """
            SELECT e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled
            FROM {{schema}}.Events AS e
            INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.unwrap(Session.class).createNativeQuery(SQL, Event.class);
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
            select t.TicketId, t.Seats
            from Ticket t
            order by t.Seats desc
            fetch first 3 rows with ties
            """;

    public static Query findLargestBookings(EntityManager em) {
        return em.createQuery(JPQL);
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

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEventsQuery {

    private static final String JPQL = """
            select e.EventId, e.Title
            from Event e
            where e.StartsAt >= {ts '2025-05-01 00:00:00'}
              and e.StartsAt < {ts '2025-06-01 00:00:00'}
            """;

    public static Query findMayEvents(EntityManager em) {
        return em.createQuery(JPQL);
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

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    private static final String JPQL = """
            select e.VenueId, cast(count(*) as Integer)
            from Event e
            where e.IsCancelled = false
            group by e.VenueId
            """;

    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createQuery(JPQL);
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

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    private static final String JPQL = """
            select e.EventId, x.TicketId
            from Event e
            join lateral (
                select t.TicketId as TicketId
                from Ticket t
                where t.EventId = e.EventId
                order by t.SoldAt, t.TicketId
                fetch first 1 rows only
            ) x
            """;

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createQuery(JPQL);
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface with the user's e-mail address: ignored, not used in the translation and not reproduced here.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID, knowledge cutoff): ignored, except the model name and ID, which fill the 'model' field of this report.",
    "The interface's system prompt (agent identity and generic safety notes on downloaded files and curl): not used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7, the Microsoft JDBC driver and SQL Server.",
    "Package: 'BoxOffice', the namespace of the input.",
    "Tables: Events, Tickets and Members are named in the source SQL; the table of Venue is not named anywhere and is assumed to be 'Venues'. Columns carry the names of the C# properties.",
    "Column types are not given. Assumed: int for int, bit for bool, a character type for string, datetime or datetime2 for DateTime, decimal for decimal. Java types: int / Integer (for int?), boolean, String, java.time.LocalDateTime, java.math.BigDecimal. Primitives are used where the C# type is not nullable, so a NULL in such a column would fail to load.",
    "Field access: the annotations stand on fields that keep the PascalCase names of the C# properties, so HQL paths are e.g. e.EventId. Getters and setters are getX/setX, also for booleans (getIsCancelled, getIsActive).",
    "The primary keys are assumed to be the single columns VenueId, MemberId, EventId and TicketId. No generator is declared because nothing is inserted. No associations are mapped; foreign keys stay plain columns as in the input.",
    "Query classes keep the input names (FindTicketsSoldAtQuery, ...) in files of the same name. Methods are the input method names in lower camel case (findTicketsSoldAt, ...). The .jpql and .sql files are named after the method in Pascal case. Queries written as native SQL have a .sql file and no .jpql file.",
    "findTicketsSoldAt takes soldAt as java.time.LocalDateTime, the counterpart of System.DateTime.",
    "findTicketsSoldAt is native SQL. Dapper/SqlClient send a DateTime parameter as T-SQL 'datetime' (rounded to 1/300 s), whereas Hibernate and the JDBC driver send datetime2(7). At compatibility level 160 the two give different equality results against both datetime and datetime2 columns when the value has milliseconds. CAST(:soldAt AS datetime) reproduces the source's parameter type; HQL cannot name that SQL type in a cast.",
    "findMembersFromPilsen binds the constant 'Plzeň' (written as \\u0148 in the Java source) as an internal parameter named 'city'. The driver sends it as nvarchar, which is equivalent to the source's N'Plzeň'. An inline HQL literal on a non-nationalized attribute would be rendered as a varchar literal, and code page 1252 would turn it into 'Plzen'.",
    "findEventsWithGroupBookings is native SQL with an entity result, obtained via Session.createNativeQuery(sql, Event.class), which is a TypedQuery<Event>. The source returns one Event per joined ticket row, so an event with several qualifying tickets appears several times. Hibernate, as I recall its HQL result handling, de-duplicates entity results of HQL queries in memory, while native queries are never de-duplicated. The columns of e.* are listed explicitly; duplicates are the same managed Event instance repeated.",
    "findLargestBookings uses HQL 'fetch first 3 rows with ties', which SQLServerDialect renders as TOP (...) WITH TIES.",
    "findMayEvents uses JDBC-escape timestamp literals at midnight, which SQLServerDialect renders as cast('...' as datetime2). The source's strings '2025-05-01' and '2025-06-01' mean the same instants under us_english/mdy, and the half-open range is kept.",
    "countOpenEventsByVenue: IsCancelled = 0 becomes '= false' (rendered as 0 for bit). count(*) is cast to Integer because T-SQL COUNT(*) is int, while HQL count would yield Long.",
    "findFirstSalePerEvent uses HQL 'join lateral' with order by and fetch first 1 rows only, which SQLServerDialect renders as CROSS APPLY (SELECT TOP ... ORDER BY ...). Events without tickets are excluded, as in the source.",
    "No query except the TOP/APPLY subqueries has an ORDER BY in the source, so row order is unspecified in both source and translation. The members of a tie group in findLargestBookings come in no defined order."
  ]
}
```