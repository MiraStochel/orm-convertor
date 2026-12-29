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
    // Hibernate removes repeated entity instances from the result of this join;
    // EclipseLink does not, so the query says DISTINCT.
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery("""
                select distinct e
                from Event e
                join e.tickets t
                where t.seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select distinct e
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
    // Hibernate reads the foreign key column without a join, so tickets
    // without a member stay in the result; the left join keeps them here.
    public static Query findTicketHolders(EntityManager em) {
        return em.createQuery("""
                select t.ticketId, m.memberId
                from Ticket t
                left join t.member m
                """);
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery
```jpql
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
    // One row per ticket that has a member; a member with several such
    // tickets is returned several times.
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery("""
                select m
                from Ticket t
                join t.member m
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```jpql
select m
from Ticket t
join t.member m
where t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    // In HQL the order by and the limit belong to the second branch of the
    // union only. JPQL has no limit inside a branch, hence native SQL.
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery("""
                select v.Name
                from {{schema}}.Venues v
                where v.City = 'Brno'
                union all
                select f.Title
                from (
                    select top (2) e.Title
                    from {{schema}}.Events e
                    where e.Capacity >= 500
                    order by e.Title desc
                ) f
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
select f.Title
from (
    select top (2) e.Title
    from {{schema}}.Events e
    where e.Capacity >= 500
    order by e.Title desc
) f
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
    // Hibernate averages an int column as float. EclipseLink would send
    // AVG(Seats), which SQL Server computes as an integer, hence native SQL.
    public static Query findAverageSeats(EntityManager em) {
        return em.createNativeQuery("""
                select e.EventId, avg(cast(t.Seats as float)) as averageSeats
                from {{schema}}.Events e
                join {{schema}}.Tickets t on t.EventId = e.EventId
                group by e.EventId
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
select e.EventId, avg(cast(t.Seats as float)) as averageSeats
from {{schema}}.Events e
join {{schema}}.Tickets t on t.EventId = e.EventId
group by e.EventId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used for the translation: a system prompt that sets the role of a Claude agent built on the Claude Agent SDK, with a note on writing speed and time estimates",
    "Supplied by the interface, not used for the translation: a context block with the user's e-mail address",
    "Supplied by the interface, not used for the translation: environment details (working directory, operating system, shells, handling of downloaded files, model name, knowledge cutoff, current date)"
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of Hibernate ORM 7.4.5.Final and EclipseLink 5.0.0 is stated from knowledge, not checked.",
    "findEventsWithGroupBookings: Hibernate removes repeated entity instances from the result list when a single entity is selected over a collection join, so each event is returned once. EclipseLink keeps the repetitions, so DISTINCT was added.",
    "findRegularBuyers: the source query has no explicit join, so I assume Hibernate does not remove repeated entities here and returns one Member per matching ticket. This is the least certain assumption; if Hibernate does remove them, the query needs 'select distinct m'. Tickets without a member are left out, because the implicit join of the source is an inner join.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column of Tickets without a join, so tickets without a member are returned with null. A left join gives the same rows provided every non-null Tickets.MemberId exists in Members.",
    "findFeaturedNames: in the HQL grammar the trailing 'order by e.title desc limit 2' belongs to the second branch of the union, not to the whole union. The result is therefore every venue name in Brno plus at most two event titles. JPQL cannot limit one branch, so the query is native SQL.",
    "findFeaturedNames selects one column, so each row is expected to arrive as the plain value and not as an Object[], as in the source query with Hibernate.",
    "findTicketBuyers: the entity join 'left join Member m on m = t.member' was written as the equivalent association join 'left join t.member m'.",
    "findAverageSeats: Hibernate casts the integer argument of avg to float on SQL Server and returns a Double. A plain avg in EclipseLink would be computed as an integer by the server, so the query is native SQL with the cast written out.",
    "The queries whose source has no order by for the whole result return their rows in no defined order, and the translation adds none.",
    "With weaving off, EclipseLink loads the to-one associations marked LAZY eagerly; this changes the number of SQL statements, not the values. The annotations were kept as in the input.",
    "The two native queries have an SqlQuery file and no JpqlQuery file."
  ]
}
```