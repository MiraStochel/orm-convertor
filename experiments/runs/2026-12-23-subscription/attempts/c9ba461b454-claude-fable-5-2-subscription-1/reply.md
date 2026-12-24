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
    @Column(name = "VenueId")
    private Integer VenueId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Nationalized
    @Column(name = "City", nullable = false, length = 60)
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId")
    private Integer MemberId;

    @Nationalized
    @Column(name = "FullName", nullable = false, length = 100)
    private String FullName;

    @Nationalized
    @Column(name = "City", length = 60)
    private String City;

    @Column(name = "Country", length = 2, columnDefinition = "char(2)")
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId")
    private Integer EventId;

    @Column(name = "VenueId", nullable = false)
    private Integer VenueId;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 200)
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

    public static Query findMembersFromPilsen(EntityManager em) {
        return em.createQuery(
                "select m.MemberId, m.FullName from Member m where m.City = :city")
                .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
select m.MemberId, m.FullName from Member m where m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "select e from Event e "
                + "inner join Ticket t on t.EventId = e.EventId "
                + "where t.Seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select e from Event e
inner join Ticket t on t.EventId = e.EventId
where t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLargestBookingsQuery {

    public static Query findLargestBookings(EntityManager em) {
        return em.createQuery(
                "select t.TicketId, t.Seats from Ticket t "
                + "order by t.Seats desc "
                + "fetch first 3 rows with ties");
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```jpql
select t.TicketId, t.Seats from Ticket t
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
                "select e.EventId, e.Title from Event e "
                + "where e.StartsAt >= datetime 2025-05-01 00:00:00 "
                + "and e.StartsAt < datetime 2025-06-01 00:00:00");
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
select e.EventId, e.Title from Event e
where e.StartsAt >= datetime 2025-05-01 00:00:00
and e.StartsAt < datetime 2025-06-01 00:00:00
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class CountOpenEventsByVenueQuery {

    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createQuery(
                "select e.VenueId, cast(count(*) as Integer) as Events "
                + "from Event e "
                + "where e.IsCancelled = false "
                + "group by e.VenueId");
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
select e.VenueId, cast(count(*) as Integer) as Events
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
                "select e.EventId, t.TicketId "
                + "from Event e "
                + "inner join Ticket t on t.EventId = e.EventId "
                + "where not exists ("
                + "select t2.TicketId from Ticket t2 "
                + "where t2.EventId = t.EventId "
                + "and (t2.SoldAt < t.SoldAt or (t2.SoldAt = t.SoldAt and t2.TicketId < t.TicketId)))");
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
select e.EventId, t.TicketId
from Event e
inner join Ticket t on t.EventId = e.EventId
where not exists (
    select t2.TicketId from Ticket t2
    where t2.EventId = t.EventId
    and (t2.SoldAt < t.SoldAt or (t2.SoldAt = t.SoldAt and t2.TicketId < t.TicketId))
)
```

REPORT:

```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note with the user's account e-mail address; it was ignored and is not used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and SQL Server only.",
    "The package is BoxOffice, the namespace of the input.",
    "Each query class keeps its source class name (FindTicketsSoldAtQuery etc.), so the Java file is named after the class and not after the source .cs file. The method is the source method name in lower camel case, and the .jpql/.sql file is named after the method in Pascal case, as in the example.",
    "Entities follow the example's conventions: field access, field names equal to the column names, Integer for keys and key-like columns, primitives for other NOT NULL int/bit columns, LocalDateTime for DATETIME/DATETIME2, BigDecimal for DECIMAL, and boolean getters named isIsActive / isIsCancelled. No associations are mapped; joins are written as entity joins with ON.",
    "NVARCHAR columns are marked @Nationalized (org.hibernate.annotations.Nationalized) so they are bound and read as Unicode. Members.Country is CHAR(2) and stays a plain String, so the server's trailing-space padding is kept as the driver returns it.",
    "findTicketsSoldAt takes soldAt as java.time.LocalDateTime. It is native SQL because Dapper/SqlClient sends a .NET DateTime as datetime, while Hibernate with the Microsoft JDBC driver sends datetime2(7); at compatibility level 160 a datetime column compared with a datetime2 parameter does not match values whose milliseconds end in 3 or 7. CAST(:soldAt AS datetime) restores the source's datetime-to-datetime comparison. For values finer than a millisecond, server-side rounding to 1/300 s is assumed to equal SqlClient's client-side rounding.",
    "findTicketsSoldAt therefore has an .sql file and no .jpql file; its rows are Object[] with the JDBC types of the columns (Integer, Integer).",
    "findMembersFromPilsen binds the text as an internal parameter named city, set inside the method, instead of a literal. Hibernate would render an HQL string literal without the N prefix, and under the CP1252 database collation that would turn the n-with-caron into a plain n and match the wrong rows. The bound string is sent as NVARCHAR, which is equivalent to the source's N'...' literal. The Java source writes the character as a Unicode escape (\\u0148) so the file does not depend on the compiler's source encoding.",
    "findEventsWithGroupBookings returns one Event per matching ticket, as the source join does; Hibernate does not de-duplicate a non-fetch join, so an event appears as often as in the source, as the same managed instance.",
    "findLargestBookings uses HQL 'fetch first 3 rows with ties', which the SQL Server dialect renders as TOP (3) WITH TIES.",
    "findMayEvents uses HQL datetime literals, which the SQL Server dialect renders as cast('...' as datetime2); this is equivalent to the source's implicit conversion of '2025-05-01' and '2025-06-01' to DATETIME2(0) at midnight.",
    "countOpenEventsByVenue casts count(*) to Integer so the value has the same type as T-SQL COUNT(*) (int) instead of Hibernate's default Long. IsCancelled = 0 is written as IsCancelled = false on the boolean attribute and renders as = 0 on the BIT column.",
    "findFirstSalePerEvent rewrites CROSS APPLY (SELECT TOP (1) ... ORDER BY SoldAt, TicketId) as a join with NOT EXISTS over the same ordering. Because SoldAt is NOT NULL and TicketId is the primary key, the ordering is total, so it returns exactly the same single ticket per event and omits events without tickets, as the source does.",
    "No query has an ORDER BY that fixes the full row order (findLargestBookings orders by Seats only), so the caller is assumed to compare rows without relying on the order of rows the source leaves undefined.",
    "The real schema name substituted for {{schema}} is assumed to be usable unquoted, as the source SQL itself writes it unquoted."
  ]
}
```