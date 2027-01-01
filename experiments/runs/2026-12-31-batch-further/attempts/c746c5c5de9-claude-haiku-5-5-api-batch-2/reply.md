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

    @Column(name = "City", length = 60)
    private String City;

    @Column(name = "Country", length = 2)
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

    @Column(name = "MemberId")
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
        String jpql = """
            select t.TicketId, t.Seats
            from Ticket t
            where t.SoldAt = :soldAt
            """;
        return em.createQuery(jpql).setParameter("soldAt", soldAt);
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```
select t.TicketId, t.Seats
from Ticket t
where t.SoldAt = :soldAt
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    public static Query FindMembersFromPilsen(EntityManager em) {
        String jpql = """
            select m.MemberId, m.FullName
            from Member m
            where m.City = :city
            """;
        return em.createQuery(jpql).setParameter("city", "Plze\u0148");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```
select m.MemberId, m.FullName
from Member m
where m.City = :city
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    public static TypedQuery<Event> FindEventsWithGroupBookings(EntityManager em) {
        String jpql = """
            select e
            from Event e
            join Ticket t on t.EventId = e.EventId
            where t.Seats >= 4
            """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e
from Event e
join Ticket t on t.EventId = e.EventId
where t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    public static Query FindLargestBookings(EntityManager em) {
        String sql = """
            SELECT TOP (3) WITH TIES t.TicketId, t.Seats
            FROM [{{schema}}].[Tickets] AS t
            ORDER BY t.Seats DESC
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindLargestBookings.sql | SqlQuery
```sql
SELECT TOP (3) WITH TIES t.TicketId, t.Seats
FROM [{{schema}}].[Tickets] AS t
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
            select e.EventId, e.Title
            from Event e
            where e.StartsAt >= :fromDate and e.StartsAt < :toDate
            """;
        return em.createQuery(jpql)
                .setParameter("fromDate", LocalDateTime.of(2025, 5, 1, 0, 0))
                .setParameter("toDate", LocalDateTime.of(2025, 6, 1, 0, 0));
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
select e.EventId, e.Title
from Event e
where e.StartsAt >= :fromDate and e.StartsAt < :toDate
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static Query CountOpenEventsByVenue(EntityManager em) {
        String jpql = """
            select e.VenueId, cast(count(e) as Integer)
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
select e.VenueId, cast(count(e) as Integer)
from Event e
where e.IsCancelled = false
group by e.VenueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    public static Query FindFirstSalePerEvent(EntityManager em) {
        String jpql = """
            select e.EventId, x.ticketId
            from Event e
            join lateral (
                select t.TicketId as ticketId
                from Ticket t
                where t.EventId = e.EventId
                order by t.SoldAt, t.TicketId
                limit 1
            ) as x
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```
select e.EventId, x.ticketId
from Event e
join lateral (
    select t.TicketId as ticketId
    from Ticket t
    where t.EventId = e.EventId
    order by t.SoldAt, t.TicketId
    limit 1
) as x
```

REPORT:

```json
{
  "model": "Claude, Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, the namespace of the input.",
    "Entity names equal the class names (Venue, Member, Event, Ticket). The entity name Member is assumed to be accepted as an identifier by the Hibernate 7.4 HQL grammar.",
    "Property names are kept in the input's PascalCase as Java field names, with getters and setters named after them (getIsActive/setIsActive for the boolean fields). Attribute references in JPQL use the same spelling.",
    "No associations are mapped. Foreign keys are scalar columns, and the joins in the queries are explicit entity joins on those columns.",
    "Column names are given explicitly with @Column(name=...). Table schema is the placeholder {{schema}}. Default naming strategies, no quoting.",
    "Country CHAR(2) is mapped as a String without special padding handling. DECIMAL(10,2) is mapped as BigDecimal with precision 10 and scale 2. DATETIME and DATETIME2 are mapped as LocalDateTime. BIT is mapped as boolean (or Integer where nullable is not applicable).",
    "MemberId in Ticket is nullable and is mapped as Integer.",
    "FindTicketsSoldAt binds a LocalDateTime parameter, which the driver sends as datetime. Equality against the datetime column is assumed to behave as in the source. If the driver sent datetime2, matching could differ for values with sub-second precision.",
    "FindMembersFromPilsen: the source literal N'Plzeň' cannot be written as an N-literal in JPQL, and a plain varchar literal would lose the non-CP1252 character ň. The city is therefore bound as a String parameter (sent as nvarchar) with the value \"Plze\\u0148\" set inside the method. The method signature keeps only em, because the source has no parameters.",
    "FindMayEvents: the date literals are bound as LocalDateTime parameters, 2025-05-01 00:00 inclusive and 2025-06-01 00:00 exclusive. The bound values are set inside the method, because the source has no parameters. The parameter names fromDate and toDate avoid the HQL keyword from.",
    "FindEventsWithGroupBookings uses an explicit join of the Ticket entity on EventId. Like Dapper's Query<Event>, it returns one Event per matching ticket row, so duplicates are kept. No ORDER BY is added, as in the source.",
    "FindLargestBookings uses native SQL, because JPQL/HQL cannot express TOP (n) WITH TIES. The SQL is the source text with the schema in brackets. It returns Object[] rows with Integer elements.",
    "CountOpenEventsByVenue: count(e) is wrapped in cast(... as Integer) so that the count type matches the int that Dapper returns for COUNT(*). The IsCancelled = 0 test is written as = false.",
    "FindFirstSalePerEvent uses an HQL inner join lateral subquery with order by and limit 1, which the documentation excerpt describes and which SQL Server renders as CROSS APPLY. The subquery is correlated through the where clause on the outer Event alias.",
    "Each query method returns Query (projections) or TypedQuery<Event> (FindEventsWithGroupBookings). Each query text is repeated in the Java file and in the matching .jpql or .sql file, and the two copies are kept identical.",
    "No persistence unit, configuration or connection code is produced, as the rules require."
  ]
}
```