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
    private int VenueId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "City")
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

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId")
    private int MemberId;

    @Column(name = "FullName")
    private String FullName;

    @Column(name = "City")
    private String City;

    @Column(name = "Country")
    private String Country;

    @Column(name = "JoinedAt")
    private LocalDateTime JoinedAt;

    @Column(name = "IsActive")
    private Boolean IsActive;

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

    public Boolean getIsActive() {
        return IsActive;
    }

    public void setIsActive(Boolean IsActive) {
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

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId")
    private int EventId;

    @Column(name = "VenueId")
    private int VenueId;

    @Column(name = "Title")
    private String Title;

    @Column(name = "StartsAt")
    private LocalDateTime StartsAt;

    @Column(name = "Capacity")
    private int Capacity;

    @Column(name = "IsCancelled")
    private Boolean IsCancelled;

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

    public Boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(Boolean IsCancelled) {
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
    @Column(name = "TicketId")
    private int TicketId;

    @Column(name = "EventId")
    private int EventId;

    @Column(name = "MemberId")
    private Integer MemberId;

    @Column(name = "Seats")
    private int Seats;

    @Column(name = "Price")
    private BigDecimal Price;

    @Column(name = "SoldAt")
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
        Query query = em.createQuery(
                "SELECT t.TicketId, t.Seats " +
                "FROM Ticket AS t " +
                "WHERE t.SoldAt = :soldAt");
        query.setParameter("soldAt", soldAt);
        return query;
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```
SELECT t.TicketId, t.Seats
FROM Ticket AS t
WHERE t.SoldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        Query query = em.createQuery(
                "SELECT m.MemberId, m.FullName " +
                "FROM Member AS m " +
                "WHERE m.City = 'Plzeň'");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
SELECT m.MemberId, m.FullName
FROM Member AS m
WHERE m.City = 'Plzeň'
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "SELECT e " +
                "FROM Event AS e, Ticket AS t " +
                "WHERE t.EventId = e.EventId " +
                "AND t.Seats >= 4", Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
SELECT e
FROM Event AS e, Ticket AS t
WHERE t.EventId = e.EventId
  AND t.Seats >= 4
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
        Query query = em.createQuery(
                "SELECT e.EventId, e.Title " +
                "FROM Event AS e " +
                "WHERE e.StartsAt >= :from " +
                "AND e.StartsAt < :to");
        query.setParameter("from", LocalDateTime.of(2025, 5, 1, 0, 0, 0));
        query.setParameter("to", LocalDateTime.of(2025, 6, 1, 0, 0, 0));
        return query;
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
SELECT e.EventId, e.Title
FROM Event AS e
WHERE e.StartsAt >= :from
  AND e.StartsAt < :to
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        Query query = em.createQuery(
                "SELECT e.VenueId, COUNT(e.EventId) " +
                "FROM Event AS e " +
                "WHERE e.IsCancelled = false " +
                "GROUP BY e.VenueId");
        return query;
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```
SELECT e.VenueId, COUNT(e.EventId)
FROM Event AS e
WHERE e.IsCancelled = false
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
  "model": "Anthropic Claude (Sonnet 4.5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input namespace is 'BoxOffice', so every file uses 'package BoxOffice;' instead of the literal example 'package Shop;' shown in the instructions (the instructions say to use the namespace of the input where it has one).",
    "Table names: the source SQL names {{schema}}.Tickets, {{schema}}.Members and {{schema}}.Events; the Venue entity is never referenced in SQL, so its table was assumed to follow the same plural pattern and mapped to {{schema}}.Venues.",
    "Column names: assumed identical to the C# property names (Dapper's default name matching), and written explicitly in @Column so the implicit naming strategy cannot change them.",
    "Type mapping: C# int -> int (Integer where the column is nullable, i.e. Ticket.MemberId), string -> String, DateTime -> java.time.LocalDateTime, decimal -> java.math.BigDecimal, bool -> Boolean (SQL Server bit).",
    "Java fields keep the PascalCase spelling of the input properties (getters/setters are getX/setX) so that the JPQL attribute paths (t.TicketId, m.FullName, e.StartsAt, e.IsCancelled, ...) match the source columns exactly.",
    "Query class names keep the input class names (FindTicketsSoldAtQuery, ...) and the method names keep the input method names (FindTicketsSoldAt, ...); the companion .jpql/.sql files are named after the method as instructed ('MethodName.jpql').",
    "FindTicketsSoldAt: the DateTime parameter is bound as java.time.LocalDateTime under the same name 'soldAt'; the equality comparison against the datetime column yields the same rows.",
    "FindMembersFromPilsen: the T-SQL literal N'Plzeň' is written as the JPQL string literal 'Plzeň'; the SQL text travels as Unicode over TDS, so the comparison behaves as with the N-prefixed literal.",
    "FindEventsWithGroupBookings: expressed as a theta-style cross join filtered by the join predicate, without DISTINCT, so that a row per matching ticket (as the source INNER JOIN produces, duplicates included) is returned.",
    "FindMayEvents: the source T-SQL date string literals '2025-05-01' and '2025-06-01' are bound as internal named parameters :from/:to holding LocalDateTime values at midnight, because JPQL has no reliable untyped date literal; the method takes no arguments and the same rows are returned.",
    "CountOpenEventsByVenue: COUNT(*) is written as COUNT(e.EventId); EventId is the primary key and never NULL, so the counts are identical.",
    "FindLargestBookings (TOP (3) WITH TIES) and FindFirstSalePerEvent (CROSS APPLY with TOP (1) ... ORDER BY) have no JPQL equivalent, so they are written as native T-SQL through em.createNativeQuery, with the schema placeholder {{schema}} kept verbatim in both the Java string and the .sql file.",
    "Projection queries return the raw jakarta.persistence.Query created by em.createQuery(jpql) / em.createNativeQuery(sql); the caller reads each row as Object[] in the order of the source select list. No query is executed and no transaction is started by the translated code.",
    "No entity relationships were mapped: the source uses only ID columns and explicit SQL joins, so associations would add behaviour the input does not have."
  ]
}
```