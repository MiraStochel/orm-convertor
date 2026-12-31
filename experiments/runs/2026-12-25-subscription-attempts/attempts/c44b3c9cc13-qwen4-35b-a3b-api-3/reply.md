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
    private Integer venueId;

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "City", nullable = false)
    private String city;

    public Integer getVenueId() {
        return venueId;
    }

    public void setVenueId(Integer venueId) {
        this.venueId = venueId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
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

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {
    @Id
    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "FullName", nullable = false)
    private String fullName;

    @Column(name = "City")
    private String city;

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer memberId) {
        this.memberId = memberId;
    }

    public String getFullName() {
        return fullName;
    }

    public void setFullName(String fullName) {
        this.fullName = fullName;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }
}
```

FILE: Event.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {
    @Id
    @Column(name = "EventId")
    private Integer eventId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "VenueId", nullable = false)
    private Venue venue;

    @Column(name = "Title", nullable = false)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private int capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean cancelled;

    @OneToMany(mappedBy = "event")
    private List<Ticket> tickets = new ArrayList<>();

    public Integer getEventId() {
        return eventId;
    }

    public void setEventId(Integer eventId) {
        this.eventId = eventId;
    }

    public Venue getVenue() {
        return venue;
    }

    public void setVenue(Venue venue) {
        this.venue = venue;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public LocalDateTime getStartsAt() {
        return startsAt;
    }

    public void setStartsAt(LocalDateTime startsAt) {
        this.startsAt = startsAt;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int capacity) {
        this.capacity = capacity;
    }

    public boolean getCancelled() {
        return cancelled;
    }

    public void setCancelled(boolean cancelled) {
        this.cancelled = cancelled;
    }

    public List<Ticket> getTickets() {
        return tickets;
    }

    public void setTickets(List<Ticket> tickets) {
        this.tickets = tickets;
    }
}
```

FILE: Ticket.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {
    @Id
    @Column(name = "TicketId")
    private Integer ticketId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "EventId", nullable = false)
    private Event event;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MemberId")
    private Member member;

    @Column(name = "Seats", nullable = false)
    private int seats;

    @Column(name = "Price", nullable = false)
    private BigDecimal price;

    public Integer getTicketId() {
        return ticketId;
    }

    public void setTicketId(Integer ticketId) {
        this.ticketId = ticketId;
    }

    public Event getEvent() {
        return event;
    }

    public void setEvent(Event event) {
        this.event = event;
    }

    public Member getMember() {
        return member;
    }

    public void setMember(Member member) {
        this.member = member;
    }

    public int getSeats() {
        return seats;
    }

    public void setSeats(int seats) {
        this.seats = seats;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }
}
```

FILE: FindEventsWithGroupBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookings {
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery("""
                select e
                from Event e
                join e.tickets t
                where t.seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e
from Event e
join e.tickets t
where t.seats >= 4
```

FILE: FindTicketHolders.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketHolders {
    public static Query findTicketHolders(EntityManager em) {
        return em.createQuery("""
                select t.ticketId, t.member.memberId
                from Ticket t
                """);
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery
```
select t.ticketId, t.member.memberId
from Ticket t
```

FILE: FindRegularBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindRegularBuyers {
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery("""
                select t.member
                from Ticket t
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
select t.member
from Ticket t
where t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery("""
                select v.Name
                from {{schema}}.Venues v
                where v.City = N'Brno'
                union all
                select e.Title
                from {{schema}}.Events e
                where e.Capacity >= 500
                order by 1 desc
                offset 0 rows
                fetch next 2 rows only
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```
select v.Name
from {{schema}}.Venues v
where v.City = N'Brno'
union all
select e.Title
from {{schema}}.Events e
where e.Capacity >= 500
order by 1 desc
offset 0 rows
fetch next 2 rows only
```

FILE: FindTicketBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        return em.createQuery("""
                select t.ticketId, m.fullName
                from Ticket t
                left join t.member m
                """);
    }
}
```

FILE: FindTicketBuyers.jpql | JpqlQuery
```
select t.ticketId, m.fullName
from Ticket t
left join t.member m
```

FILE: FindAverageSeats.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAverageSeats {
    public static Query findAverageSeats(EntityManager em) {
        return em.createNativeQuery("""
                select e.EventId, cast(avg(t.Seats) as float) as averageSeats
                from {{schema}}.Events e
                inner join {{schema}}.Tickets t on t.EventId = e.EventId
                group by e.EventId
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```
select e.EventId, cast(avg(t.Seats) as float) as averageSeats
from {{schema}}.Events e
inner join {{schema}}.Tickets t on t.EventId = e.EventId
group by e.EventId
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this assistant interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package of the translation is the input's namespace, BoxOffice, so every entity and query file is in package BoxOffice (the 'package Shop;' in the brief is read as the template's placeholder for the input namespace).",
    "The entity classes needed no annotation change: jakarta.persistence mappings, explicit table/column names and the {{schema}} schema are honoured as-is by EclipseLink, which creates and validates nothing. Lazy @ManyToOne / @OneToMany are kept exactly as in the input; they do not change any query result.",
    "FindFeaturedNames could not stay JPQL: JPQL has no set operation, so it is written as native T-SQL. It is assumed that the source HQL's 'order by e.title desc limit 2' governs the whole compound query (standard SQL reading: trailing ORDER BY / row limit belong to the union, and 'e.title' resolves to the union's single output column). The native statement therefore takes the two largest values of the combined Brno venue names and big-event titles. If instead Hibernate had applied the order/limit only to the second branch, the row set would differ; this could not be verified.",
    "For the same query, the literal 'Brno' is written as N'Brno' (NVARCHAR) to behave like the driver's Unicode parameter binding; with ASCII data the comparison result is identical either way.",
    "FindTicketBuyers: the Hibernate-specific ad-hoc join 'left join Member m on m = t.member' is rewritten as the standard JPQL 'left join t.member m', which EclipseLink's JPQL parser accepts and which produces the same outer join on Tickets.MemberId = Members.MemberId and therefore the same rows.",
    "FindAverageSeats: JPQL 'avg(t.seats)' over an INT column is executed by SQL Server as AVG over an integer, and Hibernate hands the value back as a Double, while EclipseLink would hand back the driver's Integer. The query is therefore written as native T-SQL with 'cast(avg(t.Seats) as float)', which yields the same numeric value and the same Java type (Double) in the second column, so the Object[] row matches Hibernate's element by element. The inner join keeps only events that have tickets, exactly like 'join e.tickets t'.",
    "For FindTicketHolders ('t.member.memberId') and FindRegularBuyers ('select t.member') it is assumed that EclipseLink, like Hibernate, renders an inner join through the nullable ManyToOne, so tickets without a member are dropped by both; duplicate rows (several qualifying tickets of the same member) are kept by both.",
    "No ORDER BY was added to the queries whose source has none (FindTicketHolders, FindRegularBuyers, FindTicketBuyers, FindAverageSeats): row order is left to the database, as in the source queries. FindFeaturedNames keeps its ordering, ties resolved by the database as in the source.",
    "Single-column projections (FindFeaturedNames) are returned as one scalar per row, as Hibernate does; multi-column projections come back as Object[] with the elements in the source select-list order.",
    "{{schema}} is assumed to be replaced by a plain SQL Server identifier that needs no quoting, so it is written unquoted both in the table annotations and in the native SQL statements."
  ]
}
```