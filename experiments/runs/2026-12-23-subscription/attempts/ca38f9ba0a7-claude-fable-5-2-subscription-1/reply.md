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

@Entity
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Access(AccessType.FIELD)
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

    @JdbcTypeCode(SqlTypes.CHAR)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Access(AccessType.FIELD)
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
        String sql =
            "SELECT t.TicketId, t.Seats "
            + "FROM {{schema}}.Tickets AS t "
            + "WHERE t.SoldAt = CAST(:soldAt AS datetime)";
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
        String jpql =
            "select m.MemberId, m.FullName "
            + "from Member m "
            + "where m.City = :city";
        Query query = em.createQuery(jpql);
        // "Plze\u0148" is the Unicode string Plzen with a caron on the n (U+0148);
        // it is bound as an NVARCHAR parameter, which equals the N'...' literal of the source.
        query.setParameter("city", "Plze\u0148");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
select m.MemberId, m.FullName
from Member m
where m.City = :city
```

FILE: FindEventsWithGroupBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.hibernate.Session;

public class FindEventsWithGroupBookings {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String sql =
            "SELECT e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled "
            + "FROM {{schema}}.Events AS e "
            + "INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId "
            + "WHERE t.Seats >= 4";
        return em.unwrap(Session.class).createNativeQuery(sql, Event.class);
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
        String jpql =
            "select t.TicketId, t.Seats "
            + "from Ticket t "
            + "order by t.Seats desc "
            + "fetch first 3 rows with ties";
        return em.createQuery(jpql);
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```jpql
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
        String jpql =
            "select e.EventId, e.Title "
            + "from Event e "
            + "where e.StartsAt >= datetime 2025-05-01 00:00:00 "
            + "and e.StartsAt < datetime 2025-06-01 00:00:00";
        return em.createQuery(jpql);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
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
        String jpql =
            "select e.VenueId, cast(count(*) as Integer) "
            + "from Event e "
            + "where e.IsCancelled = false "
            + "group by e.VenueId";
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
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
        String jpql =
            "select e.EventId, x.TicketId "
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
```jpql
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
    "The interface automatically attached account context containing the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); only the model identity was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7 and SQL Server behaviour.",
    "The package is BoxOffice, the namespace of the input ('package Shop;' was read as an example).",
    "Each query class is named after its input file (FindTicketsSoldAt, not FindTicketsSoldAtQuery) and its method is the source method name in lower camel case.",
    "Entity fields keep the exact property names of the input (PascalCase) and are mapped with field access, so JPQL uses e.EventId, t.Seats and so on. Getters and setters are getX/setX, including getIsCancelled/setIsCancelled and getIsActive/setIsActive for the boolean properties.",
    "Type mapping: INT NOT NULL -> int, INT NULL -> Integer, BIT -> boolean, DECIMAL(10,2) -> java.math.BigDecimal, DATETIME and DATETIME2(0) -> java.time.LocalDateTime, NVARCHAR -> String with @Nationalized, CHAR(2) -> String with JDBC type CHAR. The columnDefinition values are documentation only, since no schema is generated.",
    "No associations are mapped; the foreign keys stay scalar properties as in the input.",
    "findTicketsSoldAt: the parameter soldAt is assumed to be java.time.LocalDateTime, the counterpart of System.DateTime.",
    "findTicketsSoldAt is a native query. Dapper sends a DateTime as SQL type datetime (rounded to 1/300 s), while the JDBC driver sends a timestamp as datetime2(7). At compatibility level 160 a DATETIME column compared with a datetime2 value is widened (.003 becomes .0033333), so a plain JPQL equality would miss rows whose milliseconds end in 3 or 7. CAST(:soldAt AS datetime) reproduces the source comparison; HQL cannot cast to the T-SQL type datetime.",
    "findMembersFromPilsen: the N'...' literal of the source is replaced by the named parameter :city, which the method itself sets to the same string (written with the escape \\u0148 so the file does not depend on the source encoding). With use_nationalized_character_data off, an HQL string literal would be rendered as a non-Unicode literal, lose the caron in code page 1252 and match the wrong rows under the accent-sensitive collation. A bound string arrives as NVARCHAR.",
    "findEventsWithGroupBookings is a native query created through org.hibernate.Session (em.unwrap), which returns NativeQuery<Event>, a TypedQuery<Event>. The source returns one Event row per matching ticket, duplicates included; Hibernate 6+ removes duplicate entity instances from an HQL result that selects a single entity over a join, which would change the row count. A native query keeps every row; the same managed Event instance appears once per matching ticket. 'e.*' is written out as the six columns of Events.",
    "For the two native queries there is a .sql file and no .jpql file, because no JPQL text is executed.",
    "findLargestBookings uses 'fetch first 3 rows with ties', which the SQL Server dialect renders as TOP (3) WITH TIES; setMaxResults is not used because it would drop the ties.",
    "findMayEvents: the string literals '2025-05-01' and '2025-06-01', which SQL Server converts implicitly to datetime2 midnight, are written as HQL datetime literals with time 00:00:00.",
    "countOpenEventsByVenue: count(*) is cast to Integer because T-SQL COUNT(*) returns int (Int32 in the source), while HQL count returns Long. IsCancelled = 0 is written as = false.",
    "findFirstSalePerEvent: CROSS APPLY with TOP (1) is written as an HQL inner 'join lateral' on a subquery with 'fetch first 1 rows only', which the SQL Server dialect renders as CROSS APPLY with TOP.",
    "Queries without ORDER BY in the source have none in the translation, so their row order is unspecified in both; the caller is assumed to compare them independently of order."
  ]
}
```