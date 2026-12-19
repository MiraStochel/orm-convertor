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
        String jpql = """
                select e
                from Event e
                join e.tickets t
                where t.seats >= 4
                """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: findEventsWithGroupBookings.jpql | JpqlQuery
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
        String jpql = """
                select t.ticketId, m.memberId
                from Ticket t
                left join t.member m
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: findTicketHolders.jpql | JpqlQuery
```text
select t.ticketId, m.memberId
from Ticket t
left join t.member m
```

FILE: FindRegularBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindRegularBuyers {
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        String jpql = """
                select m
                from Ticket t
                left join t.member m
                where t.seats >= 2
                """;
        return em.createQuery(jpql, Member.class);
    }
}
```

FILE: findRegularBuyers.jpql | JpqlQuery
```text
select m
from Ticket t
left join t.member m
where t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        String sql = """
                SELECT TOP (2) q.Name
                FROM (
                    SELECT v.Name AS Name FROM {{schema}}.Venues v WHERE v.City = N'Brno'
                    UNION ALL
                    SELECT e.Title AS Name FROM {{schema}}.Events e WHERE e.Capacity >= 500
                ) q
                ORDER BY q.Name DESC
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findFeaturedNames.jpql | JpqlQuery
```text
select v.name
from Venue v
where v.city = 'Brno'
union all
select e.title
from Event e
where e.capacity >= 500
order by e.title desc
limit 2
```

FILE: findFeaturedNames.sql | SqlQuery
```sql
SELECT TOP (2) q.Name
FROM (
    SELECT v.Name AS Name FROM {{schema}}.Venues v WHERE v.City = N'Brno'
    UNION ALL
    SELECT e.Title AS Name FROM {{schema}}.Events e WHERE e.Capacity >= 500
) q
ORDER BY q.Name DESC
```

FILE: FindTicketBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        String jpql = """
                select t.ticketId, m.fullName
                from Ticket t
                left join t.member m
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: findTicketBuyers.jpql | JpqlQuery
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
        String sql = """
                SELECT e.EventId, AVG(CAST(t.Seats AS FLOAT))
                FROM {{schema}}.Events e
                INNER JOIN {{schema}}.Tickets t ON t.EventId = e.EventId
                GROUP BY e.EventId
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findAverageSeats.jpql | JpqlQuery
```text
select e.eventId, avg(t.seats) as averageSeats
from Event e
join e.tickets t
group by e.eventId
```

FILE: findAverageSeats.sql | SqlQuery
```sql
SELECT e.EventId, AVG(CAST(t.Seats AS FLOAT))
FROM {{schema}}.Events e
INNER JOIN {{schema}}.Tickets t ON t.EventId = e.EventId
GROUP BY e.EventId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package BoxOffice of the input is kept for all entity and query classes.",
    "Entity mappings are kept as in the input; EclipseLink uses the field-level @Id and @Column annotations unchanged, and the Event getter getCancelled is kept.",
    "findEventsWithGroupBookings is kept as JPQL; the join without DISTINCT returns one Event per matching ticket, as Hibernate 7 does without DISTINCT.",
    "findTicketHolders: t.member.memberId is written as left join t.member m with m.memberId, so tickets without a member yield a null second element, as the Hibernate foreign-key shortcut does.",
    "findRegularBuyers: select t.member is written as left join t.member m selecting m, assuming Hibernate's select-clause implicit join is an outer join, so tickets without a member yield a null row. If Hibernate used an inner join, the null rows would be missing.",
    "findTicketBuyers: 'left join Member m on m = t.member' is written as 'left join t.member m', which matches the same rows.",
    "findFeaturedNames: JPQL has no UNION and no LIMIT, so the query is native T-SQL: a derived table of the two UNION ALL branches, ORDER BY the union column descending and SELECT TOP (2). The .jpql file holds the source HQL for reference only; it is not executed. The source's ORDER BY on e.title is assumed to order the union by its single output column.",
    "findFeaturedNames returns one value per row (a single select item), as both EclipseLink native queries and Hibernate return scalars for one column; the caller must treat that row as a single value, not an Object[].",
    "findAverageSeats: the select alias averageSeats is dropped from the JPQL because JPQL has no select aliases; the query is native T-SQL with AVG(CAST(seats AS FLOAT)) so that the average is a floating-point value and not an integer average. This assumes Hibernate 7 computes avg over an integer column as a double, not truncated. The .jpql file holds the source HQL for reference only.",
    "Native query results: the two-column native queries return Object[] rows in select-list order; EclipseLink does not require a result class.",
    "Ordering of rows is not specified in the source; none is added for the JPQL queries, and the native ORDER BY in findFeaturedNames is the only ordering.",
    "The file names of the native-query methods' .jpql files keep the method name, and the JPQL text in each JavaQuery file is identical to its .jpql file.",
    "The {{schema}} placeholder is written as the schema of every table, including in the native SQL texts."
  ]
}
```