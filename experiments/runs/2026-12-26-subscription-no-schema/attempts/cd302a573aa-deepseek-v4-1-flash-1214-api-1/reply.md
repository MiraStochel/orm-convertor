FILE: Venue.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "venues", schema = "{{schema}}")
public class Venue {
    @Id
    @Column(name = "venueid")
    private int VenueId;

    @Column(name = "name")
    private String Name;

    @Column(name = "city")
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
@Table(name = "members", schema = "{{schema}}")
public class Member {
    @Id
    @Column(name = "memberid")
    private int MemberId;

    @Column(name = "fullname")
    private String FullName;

    @Column(name = "city")
    private String City;

    @Column(name = "country")
    private String Country;

    @Column(name = "joinedat")
    private LocalDateTime JoinedAt;

    @Column(name = "isactive")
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
@Table(name = "events", schema = "{{schema}}")
public class Event {
    @Id
    @Column(name = "eventid")
    private int EventId;

    @Column(name = "venueid")
    private int VenueId;

    @Column(name = "title")
    private String Title;

    @Column(name = "startsat")
    private LocalDateTime StartsAt;

    @Column(name = "capacity")
    private int Capacity;

    @Column(name = "iscancelled")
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
@Table(name = "tickets", schema = "{{schema}}")
public class Ticket {
    @Id
    @Column(name = "ticketid")
    private int TicketId;

    @Column(name = "eventid")
    private int EventId;

    @Column(name = "memberid")
    private Integer MemberId;

    @Column(name = "seats")
    private int Seats;

    @Column(name = "price")
    private BigDecimal Price;

    @Column(name = "soldat")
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
    public static Query FindTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createQuery(
                "select t.TicketId, t.Seats from Ticket t where t.SoldAt = :soldAt")
                .setParameter("soldAt", soldAt);
    }
}
```
FILE: FindTicketsSoldAt.jpql | JpqlQuery
```text
select t.TicketId, t.Seats from Ticket t where t.SoldAt = :soldAt
```
FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {
    public static Query FindMembersFromPilsen(EntityManager em) {
        return em.createNativeQuery(
                "SELECT m.MemberId, m.FullName FROM {{schema}}.Members AS m WHERE m.City = N'Plzeň'");
    }
}
```
FILE: FindMembersFromPilsen.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM {{schema}}.Members AS m
WHERE m.City = N'Plzeň'
```
FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {
    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "select e from Event e, Ticket t where t.EventId = e.EventId and t.Seats >= 4",
                Event.class);
    }
}
```
FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```text
select e from Event e, Ticket t where t.EventId = e.EventId and t.Seats >= 4
```
FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {
    public static Query FindLargestBookings(EntityManager em) {
        return em.createNativeQuery(
                "SELECT TOP (3) WITH TIES t.TicketId, t.Seats FROM {{schema}}.Tickets AS t ORDER BY t.Seats DESC");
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

public class FindMayEventsQuery {
    public static Query FindMayEvents(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.EventId, e.Title FROM {{schema}}.Events AS e WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'");
    }
}
```
FILE: FindMayEvents.sql | SqlQuery
```sql
SELECT e.EventId, e.Title
FROM {{schema}}.Events AS e
WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
```
FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {
    public static Query CountOpenEventsByVenue(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.VenueId, COUNT(*) AS Events FROM {{schema}}.Events AS e WHERE e.IsCancelled = 0 GROUP BY e.VenueId");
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
    public static Query FindFirstSalePerEvent(EntityManager em) {
        return em.createNativeQuery(
                "SELECT e.EventId, x.TicketId FROM {{schema}}.Events AS e CROSS APPLY (SELECT TOP (1) t.TicketId FROM {{schema}}.Tickets AS t WHERE t.EventId = e.EventId ORDER BY t.SoldAt, t.TicketId) AS x");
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Used the required package Shop as stated in the answer format, rather than the C# namespace BoxOffice.",
    "Inferred the plural table names Venues, Members, Events and Tickets; only Members, Events and Tickets are referenced by the supplied SQL.",
    "Mapped column identifiers to lowercase concatenated names, which resolve to the PascalCase columns under the specified SQL_Latin1_General_CP1_CI_AS collation.",
    "Mapped C# DateTime properties to java.time.LocalDateTime, decimal to java.math.BigDecimal, and nullable int MemberId to java.lang.Integer.",
    "Retained the literal {{schema}} token for replacement in table annotations and native SQL.",
    "Used native SQL for the T-SQL-specific queries and for queries whose Unicode literals, date literals or integer COUNT semantics depend on SQL Server behavior.",
    "Used a cross join in the Event query so that duplicate Event rows caused by multiple qualifying tickets are preserved."
  ]
}
```