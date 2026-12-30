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
                select top 2 [u].[Name]
                from (
                        select [v].[Name] as [Name]
                        from {{schema}}.[Venues] as [v]
                        where [v].[City] = N'Brno'
                        union all
                        select [e].[Title] as [Name]
                        from {{schema}}.[Events] as [e]
                        where [e].[Capacity] >= 500
                     ) as [u]
                order by [u].[Name] desc
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
select top 2 [u].[Name]
from (
        select [v].[Name] as [Name]
        from {{schema}}.[Venues] as [v]
        where [v].[City] = N'Brno'
        union all
        select [e].[Title] as [Name]
        from {{schema}}.[Events] as [e]
        where [e].[Capacity] >= 500
     ) as [u]
order by [u].[Name] desc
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
```
select e.eventId, avg(t.seats) as averageSeats
from Event e
join e.tickets t
group by e.eventId
```

REPORT:

```json
{
  "model": "Claude Opus 5 (as exposed through this assistant interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the task text shows the placeholder 'package Shop;' but also says 'the namespace of the input where it has one'. The input declares 'package BoxOffice;', so every file uses 'package BoxOffice;'. All entity, query and JPQL names in the JPQL are the simple class names, which is the default entity name in EclipseLink without a package-info.",
    "Entities: no mapping change was needed beyond keeping the schema '{{schema}}' in every @Table. Field access is used (annotations are on the fields), so the primitive int/boolean properties and the non-JavaBean getter getCancelled() are fine; no weaving is required for them.",
    "eclipselink.weaving=false: FetchType.LAZY on the @ManyToOne associations cannot be realised without weaving, so EclipseLink effectively treats them as eager. This changes no query result, only how many statements are issued.",
    "FindTicketBuyers: 'left join Member m on m = t.member' joins an abstract schema name with an ON clause, which is not a valid JPQL join_assignment (the join target must be an association path). It is written as the semantically identical 'left join t.member m', which produces the same left outer join on Tickets.MemberId, so tickets with a NULL MemberId still appear with a null fullName.",
    "FindFeaturedNames: 'limit 2' is not JPQL, and EclipseLink's JPAQL parser has no support for set operations (union all), so the query is issued with em.createNativeQuery as T-SQL. Because of that, a FindFeaturedNames.sql file is supplied instead of a FindFeaturedNames.jpql file. The SQL keeps the JPQL semantics: union all of the venue names in Brno and the titles of events with capacity >= 500, ordered descending by the (single) select-list column and reduced to the first two rows. TOP is placed on the outside of a derived table because a TOP inside the first branch of a UNION ALL would restrict that branch only, and the ORDER BY of a compound select may only reference the first branch's column.",
    "FindFeaturedNames native result shape: the select list has one column, so the rows may come back as the scalar String rather than as a one-element Object[]; this is the same ambiguity EclipseLink has for any single-column native projection and cannot be controlled from the mapping.",
    "FindTicketHolders: 't.member.memberId' is kept as an implicit join, exactly as in the input; it is assumed that EclipseLink and Hibernate treat the implicit to-one path join the same way, so tickets with a NULL MemberId are treated alike by both.",
    "FindEventsWithGroupBookings and FindRegularBuyers: no DISTINCT is added, so events with several qualifying tickets (and members with several qualifying tickets) are returned once per matching ticket, as the source query does. FindRegularBuyers may yield null elements for tickets whose member is null, as in the source.",
    "FindAverageSeats: 'avg' over the int column Seats is kept as JPQL. It is assumed that both providers follow the JPA rule that AVG over an integral argument yields a Double, whatever SQL Server's AVG(int) returns. The select-list alias 'averageSeats' is kept; it only names the result column and does not affect the row values.",
    "Row order is not specified by any of the queries; rows are compared as sets/multisets by the caller. Where FindFeaturedNames truncates to two rows, ties on the ordering column are resolved arbitrarily and could in principle differ between providers.",
    "The literal 'Brno' is written N'Brno' in the native SQL; the comparison is unaffected because the database collation SQL_Latin1_General_CP1_CI_AS is case-insensitive."
  ]
}
```