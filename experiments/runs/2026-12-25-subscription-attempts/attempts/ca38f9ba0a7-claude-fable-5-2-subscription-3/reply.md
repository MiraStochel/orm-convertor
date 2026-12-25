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
    @Column(name = "City", length = 60)
    private String City;

    @Column(name = "Country", length = 2, columnDefinition = "char(2)")
    private String Country;

    @Column(name = "JoinedAt", nullable = false, columnDefinition = "datetime")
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

    @Column(name = "MemberId")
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
        String jpql = "select m.MemberId, m.FullName "
                + "from Member m "
                + "where m.City = :city";
        Query query = em.createQuery(jpql);
        // The constant of the source query, N'Plze\u0148', bound as a Unicode (nvarchar) parameter.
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
import org.hibernate.Session;

public class FindEventsWithGroupBookings {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        String sql = "SELECT e.* "
                + "FROM {{schema}}.Events AS e "
                + "INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId "
                + "WHERE t.Seats >= 4";
        return em.unwrap(Session.class).createNativeQuery(sql, Event.class);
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
                + "where e.StartsAt >= datetime 2025-05-01 00:00:00 "
                + "and e.StartsAt < datetime 2025-06-01 00:00:00";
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
        String jpql = "select e.VenueId, cast(count(*) as Integer) "
                + "from Event e "
                + "where e.IsCancelled = false "
                + "group by e.VenueId";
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
    "The interface attached a system reminder holding the e-mail address of the user account; it was ignored and is not used anywhere in the answer.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The package of all files is BoxOffice, the namespace of the input.",
    "Entities use field access and the fields keep the PascalCase property names of the input, so the HQL paths are spelled e.EventId, t.Seats and so on. Getters and setters are get<Property> and set<Property>; the boolean ones are getIsActive/setIsActive and getIsCancelled/setIsCancelled.",
    "Type mapping: .NET DateTime becomes java.time.LocalDateTime, decimal becomes java.math.BigDecimal, int? becomes Integer, bool becomes boolean. NVARCHAR columns carry @Nationalized. No associations are mapped; foreign keys stay plain columns as in the input.",
    "The parameter soldAt of findTicketsSoldAt has the Java type java.time.LocalDateTime.",
    "findTicketsSoldAt is a native query. Dapper sends a DateTime parameter as SQL Server datetime, rounded to 1/300 second. Hibernate with the JDBC driver sends datetime2(7), and at compatibility level 160 a datetime column compared with a datetime2 value no longer matches values with fractional seconds. The SQL therefore casts the parameter to datetime, a cast HQL cannot express.",
    "findEventsWithGroupBookings is a native entity query, created through Session.createNativeQuery(sql, Event.class) so that it is a TypedQuery<Event>. The source returns one Event per qualifying ticket, duplicates included. To my knowledge an HQL query that selects an entity over a row-multiplying join has its duplicate entity instances removed in memory by Hibernate ORM 6 and 7, while a native query keeps one result per row. The same managed Event instance appears once per matching ticket.",
    "findMembersFromPilsen binds the constant N'Plzeň' as an internal parameter named city, set inside the method (written with a Unicode escape in the Java source). An inline HQL string literal would be rendered without the N prefix, and the varchar literal would lose the character ň under code page 1252. The parameter is sent as nvarchar.",
    "countOpenEventsByVenue casts count(*) to Integer, because T-SQL COUNT(*) is int and Dapper returns Int32; without the cast Hibernate returns Long.",
    "findLargestBookings uses the HQL clause 'fetch first 3 rows with ties', which the SQL Server dialect renders as TOP (3) WITH TIES.",
    "findMayEvents uses HQL datetime literals for 2025-05-01 00:00:00 and 2025-06-01 00:00:00, the values to which SQL Server converts the source string literals for the DATETIME2(0) column.",
    "findFirstSalePerEvent uses an HQL 'join lateral' subquery with 'fetch first 1 rows only', which the SQL Server dialect renders as CROSS APPLY with TOP (1).",
    "No ORDER BY was added where the source has none, so the row order of those queries (and the order among ties) is undefined in both versions, and the caller is assumed to compare such rows without regard to order.",
    "The placeholder {{schema}} stands in every @Table annotation and in both native SQL texts and is assumed to be replaced by a regular, unquoted schema identifier before compilation.",
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7 and SQL Server behaviour."
  ]
}
```