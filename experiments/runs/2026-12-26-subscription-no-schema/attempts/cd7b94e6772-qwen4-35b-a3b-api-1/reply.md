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
```text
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
```text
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
```text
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
                where v.City = 'Brno'
                union all
                select e.Title
                from {{schema}}.Events e
                where e.Capacity >= 500
                order by 1 desc
                offset 0 rows fetch next 2 rows only
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
select v.Name
from {{schema}}.Venues v
where v.City = 'Brno'
union all
select e.Title
from {{schema}}.Events e
where e.Capacity >= 500
order by 1 desc
offset 0 rows fetch next 2 rows only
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
```text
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
        return em.createQuery("""
                select e.eventId, avg(t.seats) as averageSeats
                from Event e
                join e.tickets t
                group by e.eventId
                """);
    }
}
```

FILE: FindAverageSeats.jpql | JpqlQuery
```text
select e.eventId, avg(t.seats) as averageSeats
from Event e
join e.tickets t
group by e.eventId
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the task template shows 'package Shop;' but says to use the namespace of the input; the input uses 'BoxOffice', so all files are in package BoxOffice (class names unchanged).",
    "FindFeaturedNames: 'limit 2' is a Hibernate HQL extension and JPQL set-returning queries (union all) with a trailing order by are not reliably parsable by EclipseLink's JPQL parser, so the query is issued with em.createNativeQuery as T-SQL. The semantics kept are those of the source query: all rows of both branches, ordered descending by the string column of the combined result, top 2 rows, expressed as 'order by 1 desc offset 0 rows fetch next 2 rows only' (equivalent to Hibernate's order-by-on-the-union plus fetch-first-N on SQL Server). Ties at the boundary of the top 2 remain non-deterministic in both providers.",
    "FindTicketBuyers: the source uses Hibernate's arbitrary/entity-join syntax 'left join Member m on m = t.member'; it is rewritten as the standard path join 'left join t.member m', which selects the same rows (every ticket, fullName null when the ticket has no member).",
    "FindTicketHolders: 't.member.memberId' is kept as it is. Ticket.member is an optional @ManyToOne, so both Hibernate and EclipseLink resolve it without losing rows that have no member (Hibernate either uses the foreign-key column or a LEFT OUTER JOIN, EclipseLink outer-joins the optional association); the projected memberId is null for such tickets in both.",
    "FindRegularBuyers and FindEventsWithGroupBookings are standard JPQL and are kept verbatim; EclipseLink resolves the mappedBy one-to-many collection join the same way Hibernate does (inner join, one row per ticket).",
    "FindAverageSeats: AVG over an int column is assumed to yield a Double in both providers (SQL Server AVG over an integral type returns float), and the events with no tickets are excluded by the inner join in both.",
    "Entity mappings are unchanged apart from the package; the {{schema}} placeholder is written on every table, including in the native SQL of FindFeaturedNames. Annotations sit on fields, so both providers use field access; the getter name getCancelled() for the boolean field is kept as in the input.",
    "With eclipselink.weaving=false the lazy @ManyToOne/@OneToMany settings cannot be turned into proxies, so those associations may be read eagerly; this does not change the rows any query returns.",
    "No tool, search, repository, file or extra context of any kind was used; everything came from this message and prior knowledge."
  ]
}
```