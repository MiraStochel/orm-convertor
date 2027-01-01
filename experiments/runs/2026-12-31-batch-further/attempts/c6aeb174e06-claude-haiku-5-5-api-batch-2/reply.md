FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {

    @Id
    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "Name", nullable = false)
    private String Name;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "City", nullable = false)
    private String City;

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int VenueId) {
        this.VenueId = VenueId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private int MemberId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "FullName", nullable = false)
    private String FullName;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "City", nullable = true)
    private String City;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "Country", nullable = true)
    private String Country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public int getMemberId() {
        return MemberId;
    }

    public void setMemberId(int MemberId) {
        this.MemberId = MemberId;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String FullName) {
        this.FullName = FullName;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime JoinedAt) {
        this.JoinedAt = JoinedAt;
    }

    public boolean getIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean IsActive) {
        this.IsActive = IsActive;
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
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

    public void setEventId(int EventId) {
        this.EventId = EventId;
    }

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int VenueId) {
        this.VenueId = VenueId;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime StartsAt) {
        this.StartsAt = StartsAt;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int Capacity) {
        this.Capacity = Capacity;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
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

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime SoldAt;

    public int getTicketId() {
        return TicketId;
    }

    public void setTicketId(int TicketId) {
        this.TicketId = TicketId;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int EventId) {
        this.EventId = EventId;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer MemberId) {
        this.MemberId = MemberId;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int Seats) {
        this.Seats = Seats;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal Price) {
        this.Price = Price;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime SoldAt) {
        this.SoldAt = SoldAt;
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
        Query query = em.createNativeQuery("""
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
            """);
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

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        Query query = em.createQuery("""
            SELECT m.MemberId, m.FullName
            FROM Member AS m
            WHERE m.City = :city
            """);
        query.setParameter("city", "Plze\u0148");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
SELECT m.MemberId, m.FullName
FROM Member AS m
WHERE m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    @SuppressWarnings("unchecked")
    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return (TypedQuery<Event>) em.createNativeQuery("""
            SELECT e.*
            FROM {{schema}}.Events AS e
            INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """, Event.class);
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

public class FindLargestBookingsQuery {

    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery("""
            SELECT TOP (3) WITH TIES t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            ORDER BY t.Seats DESC
            """);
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
        Query query = em.createQuery("""
            SELECT e.EventId, e.Title
            FROM Event AS e
            WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsTo
            """);
        query.setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0));
        query.setParameter("startsTo", LocalDateTime.of(2025, 6, 1, 0, 0));
        return query;
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
SELECT e.EventId, e.Title
FROM Event AS e
WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsTo
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        Query query = em.createQuery("""
            SELECT e.VenueId, CAST(COUNT(e) AS Integer)
            FROM Event AS e
            WHERE e.IsCancelled = :isCancelled
            GROUP BY e.VenueId
            """);
        query.setParameter("isCancelled", false);
        return query;
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
SELECT e.VenueId, CAST(COUNT(e) AS Integer)
FROM Event AS e
WHERE e.IsCancelled = :isCancelled
GROUP BY e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    public static Query FindFirstSalePerEvent(EntityManager em) {
        return em.createNativeQuery("""
            SELECT e.EventId, x.TicketId
            FROM {{schema}}.Events AS e
            CROSS APPLY (
                SELECT TOP (1) t.TicketId
                FROM {{schema}}.Tickets AS t
                WHERE t.EventId = e.EventId
                ORDER BY t.SoldAt, t.TicketId
            ) AS x
            """);
    }
}
```

FILE: FindFirstSalePerEvent.sql | SqlQuery
```sql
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the input namespace BoxOffice is used as the package (package BoxOffice;) instead of the example name Shop, because the rule says the package is the namespace of the input where it has one.",
    "Entity names equal the class names (Venue, Member, Event, Ticket); the JPQL uses these entity names. Properties keep the C# names (VenueId, FullName, ...) as Java field names, with getters and setters named get/set plus the property name; boolean getters are getIsActive/getIsCancelled.",
    "No associations are mapped: the Ticket.EventId and Ticket.MemberId foreign keys are plain basic columns.",
    "FindEventsWithGroupBookings is written as native SQL with the source text (SELECT e.* ... INNER JOIN ... WHERE t.Seats >= 4) and Event.class as result class, so that it returns one Event per qualifying ticket, as Dapper's Query<Event> does, with the same join text as the source. The native query is cast to TypedQuery<Event>; this assumes Hibernate's native query implementation also implements jakarta.persistence.TypedQuery.",
    "FindTicketsSoldAt is written as native SQL with WHERE t.SoldAt = CAST(:soldAt AS DATETIME). Dapper binds a DateTime parameter as datetime, which rounds to 1/300 second; a datetime2 parameter compared with the datetime column would be compared at finer precision and would miss rows with fractional milliseconds. The CAST gives the same rounding as Dapper's binding.",
    "The Plzeň literal of FindMembersFromPilsen is passed as the parameter city with the value \"Plze\\u0148\" (precomposed U+0148), because Hibernate renders non-ASCII string literals without the N prefix, which would corrupt the value. The source text is assumed to use the precomposed character.",
    "The date literals of FindMayEvents are replaced by LocalDateTime parameters at 2025-05-01 00:00 and 2025-06-01 00:00, which gives the same comparisons as the string literals converted to datetime2.",
    "The boolean literal 0 of CountOpenEventsByVenue is replaced by the parameter isCancelled = false, which binds to the bit column with the same result.",
    "COUNT(*) yields a 32-bit int in SQL Server and therefore in Dapper; the JPQL casts COUNT to Integer so that the caller gets Integer values, not Long.",
    "TOP (3) WITH TIES and CROSS APPLY with TOP (1) have no JPQL equivalent, so FindLargestBookings and FindFirstSalePerEvent are native SQL queries (createNativeQuery) with SqlQuery files; their rows are Object[] with Integer elements.",
    "No ORDER BY is added to CountOpenEventsByVenue; the order of its GROUP BY rows is undefined in both the source and the translation.",
    "DATETIME and DATETIME2 columns map to java.time.LocalDateTime. Values that come from the table compare equal to the source; caller values of FindTicketsSoldAt are rounded to DATETIME precision by the CAST, as Dapper rounds them when binding.",
    "nvarchar columns carry @JdbcTypeCode(SqlTypes.NVARCHAR) and the CHAR(2) column Country carries SqlTypes.CHAR; the query results are not affected.",
    "The Price column is mapped to BigDecimal with precision 10 and scale 2; it is not used in any query result.",
    "Each query method takes EntityManager em and the source parameter (soldAt) under the same name; methods for queries that have no source parameters take only em.",
    "Query methods keep the source names (FindTicketsSoldAt, ...) and their classes keep the source names with the Query suffix (FindTicketsSoldAtQuery, ...); the file names match the classes.",
    "The placeholder {{schema}} is written as-is in every table annotation, native SQL text and SQL file; nothing else in the schema is assumed."
  ]
}
```