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
        // Native SQL: the JDBC driver sends the parameter as datetime2(7); the column is DATETIME.
        // Under compatibility level 160 a DATETIME value widened to datetime2 keeps its 1/300 s
        // fraction (.003 -> .0033333), so the comparison must be made in DATETIME, as the source
        // (a DATETIME parameter) does.
        String sql = """
                SELECT t.TicketId, t.Seats
                FROM {{schema}}.Tickets AS t
                WHERE t.SoldAt = CAST(:soldAt AS datetime)
                """;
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
        Query query = em.createQuery(jpql);
        // The N'...' literal of the source is bound as a Unicode (nvarchar) parameter.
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

    @SuppressWarnings("unchecked")
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        // Native SQL: the source returns one Event row per matching ticket. A JPQL query that
        // selects only the entity over a join is de-duplicated in memory by Hibernate, a native
        // query is not.
        String sql = """
                SELECT e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled
                FROM {{schema}}.Events AS e
                INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
                WHERE t.Seats >= 4
                """;
        return (TypedQuery<Event>) em.createNativeQuery(sql, Event.class);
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
                where e.StartsAt >= datetime 2025-05-01 00:00:00
                  and e.StartsAt < datetime 2025-06-01 00:00:00
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
select e.EventId, e.Title
from Event e
where e.StartsAt >= datetime 2025-05-01 00:00:00
  and e.StartsAt < datetime 2025-06-01 00:00:00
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached automatically by the interface, containing the user's e-mail address; it was ignored and not used in the answer.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 6/7 and the excerpts in the message.",
    "The package is BoxOffice, the namespace of the input, read from the rule 'the namespace of the input where it has one'; 'Shop' was taken as a placeholder.",
    "Each query class is named after its input file (FindTicketsSoldAt.cs -> class FindTicketsSoldAt in FindTicketsSoldAt.java) and its static method is the source method name with a lower-case first letter, following the spelling 'findEventsWithGroupBookings' in the message.",
    "The input file BoxOffice.cs holds four classes; Java allows one public class per file, so it became Venue.java, Member.java, Event.java and Ticket.java.",
    "Entity attributes keep the PascalCase names of the C# properties (field access, annotations on the fields); the JPQL uses these names. Getters and setters are getX/setX for every field, including the booleans (getIsCancelled, getIsActive).",
    "Type mapping: INT NOT NULL -> int, INT NULL -> Integer, BIT -> boolean, DECIMAL(10,2) -> java.math.BigDecimal, DATETIME and DATETIME2(0) -> java.time.LocalDateTime, NVARCHAR and CHAR -> String. NVARCHAR columns carry org.hibernate.annotations.Nationalized so that they are bound and read as Unicode. columnDefinition values are documentation only, since no schema is generated or validated.",
    "No associations are mapped; the foreign keys stay plain scalar attributes as in the input, and joins use HQL entity joins with an ON clause.",
    "The parameter soldAt of findTicketsSoldAt has the Java type java.time.LocalDateTime, the counterpart of System.DateTime.",
    "findTicketsSoldAt is native SQL. Dapper sends soldAt as DATETIME, while Hibernate with the Microsoft driver sends datetime2(7). At compatibility level 160 a DATETIME column compared with datetime2 no longer matches values whose milliseconds end in 3 or 7, so the parameter is cast to datetime, which HQL cannot express.",
    "findEventsWithGroupBookings is native SQL with the entity result class Event. The source returns one Event row per matching ticket, duplicates included. Hibernate 6/7 de-duplicates in memory the result of an HQL query that selects a single entity over a join, and does not do so for native queries. The native query is cast to TypedQuery<Event>, which Hibernate's native query object implements. e.* is written as the explicit list of the six Events columns.",
    "For the two native queries a .sql file is supplied instead of a .jpql file, because no JPQL text exists for them.",
    "findMembersFromPilsen: the literal N'Plzeň' is bound inside the method as an internal named parameter 'city' (written with the escape \\u0148 in Java). An HQL string literal might be rendered without the N prefix and would then lose the character under code page 1252. The method signature has no parameter beyond em, as in the source.",
    "findLargestBookings uses 'fetch first 3 rows with ties', which the SQL Server dialect renders as TOP (3) WITH TIES; the order of rows among equal Seats is as undefined as in the source.",
    "findMayEvents: the string literals '2025-05-01' and '2025-06-01' compared with a DATETIME2 column are written as HQL datetime literals at midnight.",
    "countOpenEventsByVenue: count(*) is cast to Integer because T-SQL COUNT(*) returns INT, whereas HQL count() returns Long; IsCancelled = 0 is written as = false. The column alias Events is dropped because rows are read by position.",
    "findFirstSalePerEvent uses an HQL inner lateral join, which the SQL Server dialect renders as CROSS APPLY, with 'fetch first 1 rows only' rendered as TOP (1) inside the subquery.",
    "Queries without ORDER BY in the source have no ORDER BY in the translation either; the caller is assumed to compare such results regardless of row order.",
    "Table and column names are not quoted: none is a T-SQL reserved word, and the source SQL writes the schema unquoted."
  ]
}
```