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
        return em.createQuery(
                "select e from Event e join e.tickets t where t.seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select e from Event e join e.tickets t where t.seats >= 4
```

FILE: FindTicketHolders.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketHolders {
    public static Query findTicketHolders(EntityManager em) {
        return em.createQuery(
                "select t.ticketId, t.member.memberId from Ticket t");
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery
```jpql
select t.ticketId, t.member.memberId from Ticket t
```

FILE: FindRegularBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindRegularBuyers {
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery(
                "select t.member from Ticket t where t.seats >= 2",
                Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```jpql
select t.member from Ticket t where t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery(
                "select v.Name as Title "
                + "from {{schema}}.Venues v "
                + "where v.City = N'Brno' "
                + "union all "
                + "select e.Title as Title "
                + "from {{schema}}.Events e "
                + "where e.Capacity >= 500 "
                + "order by Title desc "
                + "offset 0 rows "
                + "fetch first 2 rows only");
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
select v.Name as Title
from {{schema}}.Venues v
where v.City = N'Brno'
union all
select e.Title as Title
from {{schema}}.Events e
where e.Capacity >= 500
order by Title desc
offset 0 rows
fetch first 2 rows only
```

FILE: FindTicketBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        return em.createQuery(
                "select t.ticketId, m.fullName "
                + "from Ticket t "
                + "left join t.member m");
    }
}
```

FILE: FindTicketBuyers.jpql | JpqlQuery
```jpql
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
        return em.createQuery(
                "select e.eventId, avg(t.seats) as averageSeats "
                + "from Event e "
                + "join e.tickets t "
                + "group by e.eventId");
    }
}
```

FILE: FindAverageSeats.jpql | JpqlQuery
```jpql
select e.eventId, avg(t.seats) as averageSeats
from Event e
join e.tickets t
group by e.eventId
```

REPORT:

```json
{
  "model": "Anthropic Claude (Opus 4.5); no more precise version string was supplied to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the answer keeps the input namespace `BoxOffice` rather than the literal `Shop` shown in the instructions' boilerplate; the example in the instructions likewise keeps the input's own namespace (`Harbour`), and rule 5 says to keep the input's names.",
    "Entity classes are otherwise unchanged: `jakarta.persistence` annotations, `{{schema}}` on every `@Table`, field access, same property and column names, same getter/setter spelling (including `getCancelled()`), same `FetchType.LAZY`. With `eclipselink.weaving=false` EclipseLink may simply fetch lazy associations eagerly (it logs a warning instead of building a proxy); this changes no query result. No identity columns exist, so no `@GeneratedValue` was added.",
    "FindFeaturedNames cannot be expressed in JPQL under EclipseLink: EclipseLink's JPQL parser has no `union all` set operation and no `limit` clause (both are Hibernate HQL extensions), so the query was rewritten as native T-SQL with `em.createNativeQuery`. Interpretation chosen: the `order by e.title desc` and `limit 2` apply to the whole union result, so both branches are aliased `Title` (T-SQL takes the compound result's column names from the first select), the ordering is `order by Title desc` and the row cap is `offset 0 rows fetch first 2 rows only` (T-SQL allows no `top` on a compound query). The city literal is written `N'Brno'` so the comparison against the NVARCHAR column is a nvarchar comparison. Under SQL_Latin1_General_CP1_CI_AS the descending ordering is case- and accent-insensitive, as it is for the Hibernate-generated SQL.",
    "FindTicketHolders, FindRegularBuyers and FindEventsWithGroupBookings keep the input's implicit joins. Assumption: Hibernate 7 and EclipseLink both apply inner-join semantics to the paths `e.tickets`, `t.member` and `t.member.memberId`, so the same rows come back. For `t.member.memberId` EclipseLink may read the foreign key column of Tickets instead of joining Members; because Tickets.MemberId references Members.MemberId the values, and the row set, are identical either way.",
    "FindTicketBuyers: the input's entity join `left join Member m on m = t.member` was rewritten as `left join t.member m`. EclipseLink's support for JPA entity joins with an ON clause is less certain than its support for association joins; both forms yield the same `LEFT OUTER JOIN Members ON Members.MemberId = Tickets.MemberId` and therefore the same rows, including rows with a null buyer name.",
    "`avg(t.seats)` is `Double` in EclipseLink as it is in Hibernate for an integer argument; no cast was added.",
    "Queries with no ORDER BY (all but FindFeaturedNames) have no defined row order; the answer keeps the input's text, and it is assumed the caller compares row collections irrespective of order. Where the source query can return repeated values (group bookings per event, one row per ticket) the translated JPQL likewise does not de-duplicate.",
    "No `persistence.xml`, no schema generation, no DDL: only the mapped classes and the queries are delivered, as required."
  ]
}
```