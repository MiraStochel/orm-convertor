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

    public static final String JPQL = """
        SELECT t.TicketId, t.Seats
        FROM Ticket AS t
        WHERE t.SoldAt = :soldAt
        """;

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createQuery(JPQL)
                .setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```text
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

    public static final String JPQL = """
        SELECT m.MemberId, m.FullName
        FROM Member AS m
        WHERE m.City = :city
        """;

    public static Query FindMembersFromPilsen(EntityManager em) {
        return em.createQuery(JPQL)
                .setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```text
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

    public static final String JPQL = """
        SELECT e
        FROM Event AS e
        JOIN Ticket AS t ON t.EventId = e.EventId
        WHERE t.Seats >= 4
        """;

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(JPQL, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```text
SELECT e
FROM Event AS e
JOIN Ticket AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    public static final String SQL = """
        SELECT TOP (3) WITH TIES t.TicketId, t.Seats
        FROM {{schema}}.Tickets AS t
        ORDER BY t.Seats DESC
        """;

    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery(SQL);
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

    public static final String JPQL = """
        SELECT e.EventId, e.Title
        FROM Event AS e
        WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsBefore
        """;

    public static Query FindMayEvents(EntityManager em) {
        return em.createQuery(JPQL)
                .setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("startsBefore", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```text
SELECT e.EventId, e.Title
FROM Event AS e
WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsBefore
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static final String SQL = """
        SELECT e.VenueId, COUNT(*) AS Events
        FROM {{schema}}.Events AS e
        WHERE e.IsCancelled = 0
        GROUP BY e.VenueId
        """;

    public static Query CountOpenEventsByVenue(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: CountOpenEventsByVenue.sql | SqlQuery
```sql
SELECT e.VenueId, COUNT(*) AS Events
FROM {{schema}}.Events AS e
WHERE e.IsCancelled = 0
GROUP BY e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    public static final String SQL = """
        SELECT e.EventId, x.TicketId
        FROM {{schema}}.Events AS e
        CROSS APPLY (
            SELECT TOP (1) t.TicketId
            FROM {{schema}}.Tickets AS t
            WHERE t.EventId = e.EventId
            ORDER BY t.SoldAt, t.TicketId
        ) AS x
        """;

    public static Query FindFirstSalePerEvent(EntityManager em) {
        return em.createNativeQuery(SQL);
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
  "model": "Claude, by Anthropic (exact model version not verified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input.",
    "The table of Venue is Venues (not used by any query; the input names no table for it). Members, Events and Tickets are the tables named in the queries.",
    "Entity field names and accessors keep the C# property spelling (for example VenueId, getVenueId); the mapping uses field access, and each column has the same name as its property.",
    "DateTime maps to java.time.LocalDateTime (SQL Server datetime2), and decimal maps to BigDecimal with no precision or scale declared. int maps to int, or to Integer where the column is nullable (Ticket.MemberId), string to String, bool to boolean.",
    "Member.City and Member.Country are nullable; the other mapped columns are treated as not null, though no nullable attribute is set.",
    "FindTicketsSoldAt, FindMembersFromPilsen, FindEventsWithGroupBookings and FindMayEvents are JPQL queries. Each Java file embeds the same JPQL text as a constant, and the matching .jpql file carries the same text alone.",
    "FindMembersFromPilsen: the N'Plzeň' literal is replaced by the parameter :city set to \"Plze\\u0148\" (ň, U+0148) in the Java method. A literal without the N prefix would be converted to the database code page and lose the character, and the N prefix has no JPQL equivalent in this setup.",
    "FindMayEvents: the string literals '2025-05-01' and '2025-06-01' are replaced by LocalDateTime parameters at midnight (:startsFrom, :startsBefore), which keeps the same range and avoids reserved-word parameter names such as from.",
    "FindEventsWithGroupBookings keeps the inner join without DISTINCT, so an event with several qualifying tickets appears several times, as the Dapper query does. The rows are Event entities.",
    "FindLargestBookings uses TOP (3) WITH TIES, which JPQL cannot express, so it is a native query (FindLargestBookings.sql). It has no .jpql file.",
    "CountOpenEventsByVenue is a native query, not JPQL, because JPQL COUNT returns Long while the T-SQL COUNT(*) returns int, which Dapper returns as Int32. The native query keeps the int type of both columns. It has no .jpql file.",
    "FindFirstSalePerEvent uses CROSS APPLY with TOP (1), which JPQL cannot express, so it is a native query (FindFirstSalePerEvent.sql). It has no .jpql file.",
    "The native queries embed their SQL text as a constant in the Java file as well as in the .sql file; the {{schema}} placeholder is written in both.",
    "Query methods return Query for projections (rows are Object[]) and TypedQuery<Event> for FindEventsWithGroupBookings; the parameters set inside the methods are the values of the source queries, so the methods take only the entity manager.",
    "Datetime parameters are passed as LocalDateTime without a time zone conversion, which matches the UTC process and server."
  ]
}
```