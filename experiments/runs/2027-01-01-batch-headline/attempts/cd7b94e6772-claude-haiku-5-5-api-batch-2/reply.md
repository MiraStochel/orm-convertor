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
                select m
                from Ticket t
                left join t.member m
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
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
        return em.createNativeQuery("""
                select v.Name as Label
                from {{schema}}.Venues v
                where v.City = 'Brno'
                union all
                select e.Title as Label
                from {{schema}}.Events e
                where e.Capacity >= 500
                order by Label desc
                offset 0 rows fetch next 2 rows only
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```
select v.Name as Label
from {{schema}}.Venues v
where v.City = 'Brno'
union all
select e.Title as Label
from {{schema}}.Events e
where e.Capacity >= 500
order by Label desc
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
        return em.createNativeQuery("""
                select e.EventId, cast(avg(cast(t.Seats as float)) as float) as averageSeats
                from {{schema}}.Events e
                join {{schema}}.Tickets t on t.EventId = e.EventId
                group by e.EventId
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```
select e.EventId, cast(avg(cast(t.Seats as float)) as float) as averageSeats
from {{schema}}.Events e
join {{schema}}.Tickets t on t.EventId = e.EventId
group by e.EventId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not exposed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, as in the input; the input has a namespace, so it is kept.",
    "Entity classes keep field access (annotations on fields, @Id on fields) and the names of the input's properties; Event.getCancelled/setCancelled are kept as in the input.",
    "Entity names are the simple class names (default); no JPQL text uses the entity name Member, so the reserved word MEMBER does not appear as an entity name.",
    "The attribute path t.member is kept in JPQL; I assume EclipseLink's JPQL parser accepts the reserved word MEMBER as an attribute name after a dot. The attribute is not renamed.",
    "FindEventsWithGroupBookings: Event rows are returned with duplicates (one per matching ticket), as Hibernate does for a plain join without DISTINCT; EclipseLink does not remove duplicates either.",
    "FindTicketHolders: t.member.memberId is written as left join t.member m with m.memberId. In Hibernate it reads the foreign key without a join and returns null for a ticket without a member. The left join gives the same result, assuming the foreign key constraint keeps every non-null MemberId pointing at an existing member. EclipseLink would otherwise join with an inner join, which would drop tickets without a member.",
    "FindTicketBuyers: 'left join Member m on m = t.member' is written as left join t.member m; both compare the same key. Entity comparison in an ON clause is not relied upon.",
    "FindRegularBuyers: select t.member is written as select m with a left join, so a ticket without a member yields a null element, as Hibernate's implicit join in the select clause does. I assume Hibernate renders that implicit join as a left join.",
    "FindFeaturedNames is a native query in T-SQL, because JPQL has no UNION and no LIMIT. The ORDER BY uses the column alias Label, because T-SQL allows only the first select's column names or aliases after a UNION; 'e.title' cannot be used. 'limit 2' becomes 'offset 0 rows fetch next 2 rows only'. Only the SqlQuery file is given for it, since there is no JPQL text; the JavaQuery file holds the SQL inline.",
    "FindAverageSeats is a native query in T-SQL, because JPQL avg() over an integer column could yield an integer result on SQL Server. I assume Hibernate's avg over an integer argument computes in floating point and returns Double, so the SQL casts the argument to float and the result to float (Double over JDBC).",
    "For the single-column projection FindFeaturedNames, both Hibernate and EclipseLink return the scalar value, not an Object[]; the select list is kept unchanged, and I assume the caller normalizes single-value rows the same way for both.",
    "Result types: Integer ids from int columns, String from nvarchar, Double from the float cast, and Boolean/bit and datetime2 mappings follow the EclipseLink defaults for SQL Server.",
    "The FK constraints of Tickets.MemberId and Events.VenueId are assumed to exist, so that joins through them do not lose rows or change values.",
    "The text blocks in the query classes are identical to the .jpql and .sql files, and the JPQL is passed inline to em.createQuery, as in the input.",
    "The schema placeholder {{schema}} is written on every table, in annotations and in the SQL text, as the rules require."
  ]
}
```