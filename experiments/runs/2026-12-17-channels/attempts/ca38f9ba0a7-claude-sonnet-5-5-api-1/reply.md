FILE: Venue.java | JavaEntity
```java
package Shop;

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

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int venueId) {
        this.VenueId = venueId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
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

    public void setMemberId(int memberId) {
        this.MemberId = memberId;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String fullName) {
        this.FullName = fullName;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        this.Country = country;
    }

    public LocalDateTime getJoinedAt() {
        return JoinedAt;
    }

    public void setJoinedAt(LocalDateTime joinedAt) {
        this.JoinedAt = joinedAt;
    }

    public boolean getIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean isActive) {
        this.IsActive = isActive;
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

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime StartsAt;

    @Column(name = "Capacity", nullable = false)
    private int Capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int eventId) {
        this.EventId = eventId;
    }

    public int getVenueId() {
        return VenueId;
    }

    public void setVenueId(int venueId) {
        this.VenueId = venueId;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        this.Title = title;
    }

    public LocalDateTime getStartsAt() {
        return StartsAt;
    }

    public void setStartsAt(LocalDateTime startsAt) {
        this.StartsAt = startsAt;
    }

    public int getCapacity() {
        return Capacity;
    }

    public void setCapacity(int capacity) {
        this.Capacity = capacity;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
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

    public void setTicketId(int ticketId) {
        this.TicketId = ticketId;
    }

    public int getEventId() {
        return EventId;
    }

    public void setEventId(int eventId) {
        this.EventId = eventId;
    }

    public Integer getMemberId() {
        return MemberId;
    }

    public void setMemberId(Integer memberId) {
        this.MemberId = memberId;
    }

    public int getSeats() {
        return Seats;
    }

    public void setSeats(int seats) {
        this.Seats = seats;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        this.Price = price;
    }

    public LocalDateTime getSoldAt() {
        return SoldAt;
    }

    public void setSoldAt(LocalDateTime soldAt) {
        this.SoldAt = soldAt;
    }
}
```

FILE: FindTicketsSoldAt.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAt {

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        String jpql = """
            select t.TicketId, t.Seats
            from Ticket t
            where t.SoldAt = :soldAt
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("soldAt", soldAt);
        return query;
    }
}
```

FILE: FindTicketsSoldAt.jpql | JpqlQuery
```
select t.TicketId, t.Seats
from Ticket t
where t.SoldAt = :soldAt
```

FILE: FindMembersFromPilsen.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsen {

    public static Query findMembersFromPilsen(EntityManager em) {
        String jpql = """
            select m.MemberId, m.FullName
            from Member m
            where m.City = :city
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("city", "Plzeň");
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookings {

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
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

FILE: FindLargestBookings.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookings {

    public static Query findLargestBookings(EntityManager em) {
        String jpql = """
            select t.TicketId, t.Seats
            from Ticket t
            order by t.Seats desc
            fetch first 3 rows with ties
            """;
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEvents {

    public static Query findMayEvents(EntityManager em) {
        String jpql = """
            select e.EventId, e.Title
            from Event e
            where e.StartsAt >= {ts '2025-05-01 00:00:00'}
              and e.StartsAt < {ts '2025-06-01 00:00:00'}
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```
select e.EventId, e.Title
from Event e
where e.StartsAt >= {ts '2025-05-01 00:00:00'}
  and e.StartsAt < {ts '2025-06-01 00:00:00'}
```

FILE: CountOpenEventsByVenue.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenue {

    public static Query countOpenEventsByVenue(EntityManager em) {
        String jpql = """
            select e.VenueId, cast(count(*) as integer)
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
select e.VenueId, cast(count(*) as integer)
from Event e
where e.IsCancelled = false
group by e.VenueId
```

FILE: FindFirstSalePerEvent.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEvent {

    public static Query findFirstSalePerEvent(EntityManager em) {
        String jpql = """
            select e.EventId, t.TicketId
            from Event e
            join Ticket t on t.EventId = e.EventId
            where not exists (
                select 1
                from Ticket t2
                where t2.EventId = e.EventId
                  and (t2.SoldAt < t.SoldAt
                       or (t2.SoldAt = t.SoldAt and t2.TicketId < t.TicketId))
            )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```
select e.EventId, t.TicketId
from Event e
join Ticket t on t.EventId = e.EventId
where not exists (
    select 1
    from Ticket t2
    where t2.EventId = e.EventId
      and (t2.SoldAt < t.SoldAt
           or (t2.SoldAt = t.SoldAt and t2.TicketId < t.TicketId))
)
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Shop as the task prescribes, although the C# namespace is BoxOffice. Entities keep the input names, and fields are named exactly like the C# properties (capitalised) with field access, so JPQL uses t.TicketId, t.Seats and so on.",
    "Each query file is named after its input file, e.g. FindTicketsSoldAt.java, with class FindTicketsSoldAt and a camel-case method findTicketsSoldAt(EntityManager em, ...). The Query suffix of the C# class names is dropped. The .jpql files carry the same text as the Java string.",
    "C# DateTime maps to java.time.LocalDateTime. The soldAt parameter is a LocalDateTime. It is assumed that soldAt values are exactly representable in DATETIME (3.33 ms resolution), because Hibernate binds it as datetime2.",
    "C# decimal maps to BigDecimal (precision 10, scale 2). int? maps to Integer. CHAR(2) maps to String.",
    "NVARCHAR columns are marked @Nationalized so that string parameters are bound as Unicode.",
    "FindMembersFromPilsen: the literal N'Plzeň' is set as the named parameter :city in the Java method, so no non-Unicode literal can lose the character ň. The .jpql file therefore contains :city.",
    "FindEventsWithGroupBookings uses an entity join (Event join Ticket on ...) because there is no association between the entities. Like the SQL inner join, it returns an event once per qualifying ticket, with duplicates kept.",
    "FindLargestBookings uses HQL 'fetch first 3 rows with ties', which the SQL Server dialect renders as TOP (3) WITH TIES.",
    "FindMayEvents uses JDBC timestamp escape literals {ts ...} for the date bounds.",
    "CountOpenEventsByVenue casts COUNT(*) to integer so the value is an Integer, like the int from SQL Server, not a Long. The alias Events is dropped because projections are read by position.",
    "FindFirstSalePerEvent replaces CROSS APPLY with TOP (1) ORDER BY SoldAt, TicketId by an inner join to the ticket for which no earlier ticket (by SoldAt, then TicketId) exists on the same event. This gives one row per event that has tickets, and events without tickets are dropped as in CROSS APPLY.",
    "Projection queries return Object[] rows because every one of them has two select items. No tools, sources or extra context were used."
  ]
}
```