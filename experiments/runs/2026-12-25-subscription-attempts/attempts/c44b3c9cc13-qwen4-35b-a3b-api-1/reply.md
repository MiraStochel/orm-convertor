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
                from Event e, Ticket t
                where t.event = e
                  and t.seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e
from Event e, Ticket t
where t.event = e
  and t.seats >= 4
```

FILE: FindTicketHolders.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketHolders {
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
```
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
        String sql = """
                select u.[name]
                from (
                    select v.[Name] as [name]
                    from {{schema}}.[Venues] v
                    where v.[City] = N'Brno'
                    union all
                    select e.[Title] as [name]
                    from {{schema}}.[Events] e
                    where e.[Capacity] >= 500
                ) u
                order by u.[name] desc
                offset 0 rows fetch next 2 rows only
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
select u.[name]
from (
    select v.[Name] as [name]
    from {{schema}}.[Venues] v
    where v.[City] = N'Brno'
    union all
    select e.[Title] as [name]
    from {{schema}}.[Events] e
    where e.[Capacity] >= 500
) u
order by u.[name] desc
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
                from Event e, Ticket t
                where t.event = e
                group by e.eventId
                """);
    }
}
```

FILE: FindAverageSeats.jpql | JpqlQuery
```
select e.eventId, avg(t.seats) as averageSeats
from Event e, Ticket t
where t.event = e
group by e.eventId
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - the exact model/version identifier is not surfaced by this interface; it is a Claude model from Anthropic",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the instruction says 'package Shop; - the namespace of the input where it has one'. The input has the namespace 'BoxOffice', so every translated file uses 'package BoxOffice;' (class names, property names, query method names unchanged).",
    "Query side-car file names: 'MethodName.jpql' / the SqlQuery file were named after the query class base name (FindEventsWithGroupBookings.jpql, FindFeaturedNames.sql, ...), matching the .java file names; the JPQL/SQL text is exactly the statement used in the Java code.",
    "EclipseLink has no JPQL set-operation (UNION ALL) and no JPQL LIMIT clause, so FindFeaturedNames was translated to native T-SQL. Its semantics were read as: union all of the venue names in city 'Brno' and the titles of events with capacity >= 500, ordered descending on that single result column, then the first two rows. 'order by e.title desc limit 2' became 'order by u.[name] desc offset 0 rows fetch next 2 rows only' (SQL Server 2022 supports OFFSET/FETCH; ordering is applied before the row limit, as JPQL semantics require). The literal is written N'Brno' so the comparison is against NVARCHAR without any implicit conversion; the result is identical to the untyped literal.",
    "All tables are written with the schema {{schema}} in the native SQL, and the entity mappings keep schema = \"{{schema}}\".",
    "Association traversals were rewritten in a form EclipseLink parses without relying on implicit-join behaviour, with no change in the returned rows: 'join e.tickets t' (inner join over the collection) became the equivalent inner join 'from Event e, Ticket t where t.event = e' in FindEventsWithGroupBookings and FindAverageSeats; 't.member.memberId' in FindTicketHolders became 'left join t.member m' selecting m.memberId (a LEFT join, so tickets without a member still yield a row with a null member id, as in Hibernate); the ad-hoc 'left join Member m on m = t.member' in FindTicketBuyers became 'left join t.member m'.",
    "FindRegularBuyers keeps 'select t.member' so that a ticket without a member still produces a null element, exactly as the Hibernate query does; EclipseLink generates an outer join for this optional to-one association.",
    "The duplicate rows produced by joining over the Tickets collection are kept (no DISTINCT added), so FindEventsWithGroupBookings returns one Event row per qualifying ticket, as the source query does. No ORDER BY was added anywhere the source had none, so row order is not guaranteed by either translation.",
    "avg(t.seats) was kept as JPQL avg() rather than native SQL: both providers emit AVG(SEATS) against SQL Server, where AVG over an INT column yields an integral value; the Java type of that element (Double in EclipseLink, as Hibernate's avg() is also typed as a floating value) is assumed to agree. If the caller compares the element by exact type, this is the one place where a residual difference is conceivable.",
    "Entity mappings were left as in the input (jakarta.persistence annotations, same table/column names, LAZY to-one relations, bidirectional one-to-many mappedBy = \"event\", no cascade, no fetch on the collection). With eclipselink.weaving = false EclipseLink may resolve the lazy associations eagerly, which does not change any returned row; none of the queries reads the collection or the venue/member reference as an attribute, and no lazy-loading call can occur after the queries are run.",
    "Column-name case is irrelevant here: the database collation is SQL_Latin1_General_CP1_CI_AS (case-insensitive identifiers) and no identifier quoting is configured, so the explicitly given mixed-case names resolve to the same columns whether or not EclipseLink would upper-case them.",
    "The single-column projection of FindFeaturedNames is returned by em.createNativeQuery as scalar String values, exactly as the Hibernate JPQL single-select returned scalar Strings; the two-column projections are returned as Object[] in the source select-list order."
  ]
}
```