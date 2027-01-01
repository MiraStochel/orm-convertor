FILE: Venue.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAtQuery {

    private static final String JPQL = """
            SELECT t.TicketId, t.Seats
            FROM Ticket AS t
            WHERE t.SoldAt = :soldAt
            """;

    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createQuery(JPQL).setParameter("soldAt", soldAt);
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    private static final String JPQL = """
            SELECT m.MemberId, m.FullName
            FROM Member AS m
            WHERE m.City = :city
            """;

    public static Query FindMembersFromPilsen(EntityManager em) {
        return em.createQuery(JPQL).setParameter("city", "Plze\u0148");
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    private static final String JPQL = """
            SELECT e
            FROM Event AS e, Ticket AS t
            WHERE t.EventId = e.EventId AND t.Seats >= 4
            """;

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(JPQL, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
SELECT e
FROM Event AS e, Ticket AS t
WHERE t.EventId = e.EventId AND t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    private static final String SQL = """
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindMayEventsQuery {

    private static final String JPQL = """
            SELECT e.EventId, e.Title
            FROM Event AS e
            WHERE e.StartsAt >= :startsFrom AND e.StartsAt < :startsTo
            """;

    public static Query FindMayEvents(EntityManager em) {
        return em.createQuery(JPQL)
                .setParameter("startsFrom", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("startsTo", LocalDateTime.of(2025, 6, 1, 0, 0));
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    private static final String SQL = """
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    private static final String SQL = """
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names: Members, Events and Tickets are taken from the SQL text; Venues is assumed for the Venue class, which no query uses.",
    "Column names equal the C# property names; the Java fields keep the PascalCase names of the input (rule 5), with getters and setters named get/set plus that name (getIsActive, getIsCancelled for the booleans).",
    "Type mapping: int to int (Integer for the nullable Ticket.MemberId), DateTime to LocalDateTime (datetime2), decimal to BigDecimal, bool to boolean, string to String. Column lengths and precisions are left at defaults since the schema is not given and nothing is generated.",
    "Member.City and Member.Country are nullable; the other columns are mapped as non-null by convention and nothing is validated.",
    "Entity name Member is used unqualified in JPQL; I assume Hibernate 7 accepts MEMBER as an identifier in the from clause.",
    "JPQL has no Unicode string literal without an N prefix and no date literal, so the city 'Plzeň' (written as Plze\\u0148 in Java to avoid source encoding issues) and the dates 2025-05-01 and 2025-06-01 (midnight) are bound as parameters inside the query method. The source methods take no parameters, so the signatures carry only EntityManager, apart from FindTicketsSoldAt which keeps its soldAt parameter.",
    "The boolean filter IsCancelled = 0 is written as a native query, together with COUNT(*), so that the count is returned as Integer as Dapper returns it, not as Long (JPQL count returns Long).",
    "FindLargestBookings (TOP WITH TIES) and FindFirstSalePerEvent (CROSS APPLY with TOP) are native SQL because JPQL cannot express them.",
    "FindEventsWithGroupBookings is written as an implicit join (FROM Event, Ticket WHERE t.EventId = e.EventId) to match the inner join; duplicate Event rows per matching ticket are kept, as Dapper returns them.",
    "JPQL and native SQL are written inline in the Java files as text blocks and duplicated in the .jpql and .sql files, so each Java file compiles alone.",
    "The {{schema}} placeholder is written in every table annotation and every SQL text, as required."
  ]
}
```