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
    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "City", nullable = false, length = 60)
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
    @Column(name = "MemberId", nullable = false)
    private int MemberId;

    @Column(name = "FullName", nullable = false, length = 100)
    private String FullName;

    @Column(name = "City", nullable = true, length = 60)
    private String City;

    @Column(name = "Country", nullable = true, length = 2)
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

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private int EventId;

    @Column(name = "VenueId", nullable = false)
    private int VenueId;

    @Column(name = "Title", nullable = false, length = 200)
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
        // native SQL: CAST to DATETIME rounds the parameter the way the Dapper datetime parameter is rounded,
        // so it compares with the DATETIME column at the same precision
        String sql = """
            SELECT t.TicketId, t.Seats
            FROM [{{schema}}].[Tickets] AS t
            WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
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
FROM [{{schema}}].[Tickets] AS t
WHERE t.SoldAt = CAST(:soldAt AS DATETIME)
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        String jpql = """
            SELECT m.MemberId, m.FullName
            FROM Member AS m
            WHERE m.City = :city
            """;
        Query query = em.createQuery(jpql);
        // N'Plzeň' written with an escape; the value is bound as a Unicode string parameter
        query.setParameter("city", "Plze\u0148");
        return query;
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```jpql
SELECT m.MemberId, m.FullName
FROM Member AS m
WHERE m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindEventsWithGroupBookingsQuery {

    public static Query FindEventsWithGroupBookings(EntityManager em) {
        // native SQL with an entity result: a JPQL entity join would return each Event once,
        // while the Dapper query returns one Event per matching ticket row
        String sql = """
            SELECT e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled
            FROM [{{schema}}].[Events] AS e
            INNER JOIN [{{schema}}].[Tickets] AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;
        return em.createNativeQuery(sql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.sql | SqlQuery
```sql
SELECT e.EventId, e.VenueId, e.Title, e.StartsAt, e.Capacity, e.IsCancelled
FROM [{{schema}}].[Events] AS e
INNER JOIN [{{schema}}].[Tickets] AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    public static Query FindLargestBookings(EntityManager em) {
        // TOP (3) WITH TIES keeps the rows whose rank by Seats DESC is at most 3;
        // rank = 1 + number of rows with strictly greater Seats
        String jpql = """
            SELECT t.TicketId, t.Seats
            FROM Ticket AS t
            WHERE (SELECT COUNT(t2.TicketId) FROM Ticket AS t2 WHERE t2.Seats > t.Seats) < 3
            ORDER BY t.Seats DESC
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```jpql
SELECT t.TicketId, t.Seats
FROM Ticket AS t
WHERE (SELECT COUNT(t2.TicketId) FROM Ticket AS t2 WHERE t2.Seats > t.Seats) < 3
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
        String jpql = """
            SELECT e.EventId, e.Title
            FROM Event AS e
            WHERE e.StartsAt >= :fromAt AND e.StartsAt < :toAt
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("fromAt", LocalDateTime.of(2025, 5, 1, 0, 0, 0));
        query.setParameter("toAt", LocalDateTime.of(2025, 6, 1, 0, 0, 0));
        return query;
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```jpql
SELECT e.EventId, e.Title
FROM Event AS e
WHERE e.StartsAt >= :fromAt AND e.StartsAt < :toAt
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        String jpql = """
            SELECT e.VenueId, CAST(COUNT(e.EventId) AS Integer)
            FROM Event AS e
            WHERE e.IsCancelled = false
            GROUP BY e.VenueId
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```jpql
SELECT e.VenueId, CAST(COUNT(e.EventId) AS Integer)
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
        // one row per event that has a ticket: the ticket that is first by (SoldAt, TicketId)
        String jpql = """
            SELECT e.EventId, t.TicketId
            FROM Event AS e, Ticket AS t
            WHERE t.EventId = e.EventId
              AND NOT EXISTS (
                  SELECT t2.TicketId
                  FROM Ticket AS t2
                  WHERE t2.EventId = e.EventId
                    AND (t2.SoldAt < t.SoldAt
                         OR (t2.SoldAt = t.SoldAt AND t2.TicketId < t.TicketId)))
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```jpql
SELECT e.EventId, t.TicketId
FROM Event AS e, Ticket AS t
WHERE t.EventId = e.EventId
  AND NOT EXISTS (
      SELECT t2.TicketId
      FROM Ticket AS t2
      WHERE t2.EventId = e.EventId
        AND (t2.SoldAt < t.SoldAt
             OR (t2.SoldAt = t.SoldAt AND t2.TicketId < t.TicketId)))
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input, not Shop: the example in the rules was read as a placeholder.",
    "Field, property and method names keep the input spelling (PascalCase); getters and setters follow them. Hibernate uses field access because @Id sits on the fields.",
    "Entity names are the default class names (Venue, Member, Event, Ticket). Member is used as an entity name in JPQL; I assumed Hibernate 7 accepts this identifier.",
    "Column names equal the database column names, given explicitly in @Column, so the default physical naming strategy changes nothing.",
    "Nullable columns Members.City, Members.Country and Tickets.MemberId are mapped as String, String and Integer. Country is CHAR(2) and is mapped as String with length 2; no trimming is applied.",
    "DATETIME and DATETIME2(0) columns are mapped to java.time.LocalDateTime; DECIMAL(10,2) to BigDecimal with precision 10 and scale 2; BIT to boolean.",
    "The Dapper query class names are kept as the class names, and each file is named after its class. The JPQL file is named after the method, as the form requires.",
    "The Dapper queries that return dynamic rows become Query objects; each row is an Object[] in select-list order.",
    "FindMembersFromPilsen: the N'Plzeň' literal cannot be written as an HQL literal with a national prefix, so the value is bound as a parameter (:city) to the string Plze\u0148 (U+0148, n with caron). The driver sends a bound String as nvarchar (sendStringParametersAsUnicode = true), so the comparison runs in Unicode with the same collation.",
    "FindTicketsSoldAt: the source compares the DATETIME column with a .NET DateTime parameter, which is sent as DATETIME and rounded to 1/300 s. A JPQL comparison binds the value as datetime2, which compares at full precision and misses values that the source matches. The query is therefore native SQL with CAST(:soldAt AS DATETIME), which rounds the parameter the same way. Its SQL is in the SqlQuery file FindTicketsSoldAt.sql; no JpqlQuery file is written for the two native queries, because their text is SQL.",
    "FindEventsWithGroupBookings: a JPQL entity join returns each Event once (Hibernate filters duplicate entities), while Dapper's Query<Event> returns one Event per matching ticket row. The query is therefore native SQL with an entity result (createNativeQuery(sql, Event.class)), which keeps the rows as the source returns them. A native query is not typed, so this one method returns Query instead of TypedQuery<Event>; the caller reads the Event entities from getResultList().",
    "FindLargestBookings: TOP (3) WITH TIES is rewritten in JPQL as rank <= 3, where rank is 1 plus the number of rows with strictly greater Seats. The rows are the same as SQL Server returns. The order among tied Seats values is unspecified in both versions, so no tiebreaker is added.",
    "FindMayEvents: the literals '2025-05-01' and '2025-06-01' are bound as LocalDateTime parameters fromAt and toAt at midnight, which is what SQL Server's implicit conversion gives for these ISO strings with DATEFORMAT mdy.",
    "CountOpenEventsByVenue: the count is cast to Integer in JPQL so that the value type matches the int returned by Dapper for COUNT(*); IsCancelled = false is the boolean literal form for the BIT column.",
    "FindFirstSalePerEvent: CROSS APPLY with TOP (1) ordered by (SoldAt, TicketId) is rewritten as a NOT EXISTS over tickets of the same event that sort earlier. Events without tickets are excluded, as CROSS APPLY excludes them. TicketId is unique, so exactly one row per event.",
    "Apart from the two native queries, the JPQL text is embedded in each Java query method and also written in its JpqlQuery file.",
    "The {{schema}} placeholder is written in every @Table annotation and in the SQL text of the two native queries as [{{schema}}]; the JPQL texts use entity names only.",
    "No tool, source or context beyond this message was used to produce this answer."
  ]
}
```