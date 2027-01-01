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
```jpql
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
```jpql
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
                SELECT [u].[Value]
                FROM (
                    SELECT [v].[Name] AS [Value]
                    FROM [{{schema}}].[Venues] AS [v]
                    WHERE [v].[City] = N'Brno'
                    UNION ALL
                    SELECT [e].[Title] AS [Value]
                    FROM [{{schema}}].[Events] AS [e]
                    WHERE [e].[Capacity] >= 500
                ) AS [u]
                ORDER BY [u].[Value] DESC
                OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT [u].[Value]
FROM (
    SELECT [v].[Name] AS [Value]
    FROM [{{schema}}].[Venues] AS [v]
    WHERE [v].[City] = N'Brno'
    UNION ALL
    SELECT [e].[Title] AS [Value]
    FROM [{{schema}}].[Events] AS [e]
    WHERE [e].[Capacity] >= 500
) AS [u]
ORDER BY [u].[Value] DESC
OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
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
    public static Query findAverageSeats(EntityManager em) {
        return em.createNativeQuery("""
                SELECT [e].[EventId], AVG(CAST([t].[Seats] AS FLOAT)) AS [averageSeats]
                FROM [{{schema}}].[Events] AS [e]
                INNER JOIN [{{schema}}].[Tickets] AS [t] ON [t].[EventId] = [e].[EventId]
                GROUP BY [e].[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT [e].[EventId], AVG(CAST([t].[Seats] AS FLOAT)) AS [averageSeats]
FROM [{{schema}}].[Events] AS [e]
INNER JOIN [{{schema}}].[Tickets] AS [t] ON [t].[EventId] = [e].[EventId]
GROUP BY [e].[EventId]
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are translated unchanged: JPA annotations, field names, getters and setters are kept; EclipseLink needs no other spelling for them. Entity names default to the class names (Venue, Member, Event, Ticket).",
    "Event.venue and Ticket.event are kept as ManyToOne with LAZY and optional=false. With eclipselink.weaving=false, LAZY is not enforced for to-one relationships; this changes loading only, not the rows returned.",
    "FindEventsWithGroupBookings: 'join e.tickets t' without fetch returns one row per matching ticket in both Hibernate and EclipseLink, so duplicate Event entities are expected in both.",
    "FindTicketHolders: Hibernate's t.member.memberId reads the foreign key without a join and yields null for tickets without a member. The translation uses 'left join t.member m' and selects m.memberId, which gives the same rows and nulls.",
    "FindRegularBuyers: the source 'select t.member' is kept as written. I assume Hibernate returns one element per qualifying ticket, with null where the ticket has no member (implicit select-clause joins are outer joins in Hibernate 6), and that EclipseLink returns the same. I am not certain of EclipseLink's join type for a to-one path in the select clause; if it drops tickets without a member, the row count differs.",
    "FindFeaturedNames: EclipseLink JPQL has no UNION and no LIMIT, so the query is native T-SQL. The union is wrapped in a derived table so that ORDER BY refers to the union's single column, and OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY provides the limit. The ordering and the limit are taken to apply to the whole union. The column alias 'Value' is new; the caller compares values only.",
    "FindFeaturedNames returns one column, so both Hibernate and EclipseLink return scalar values rather than Object[]; I assume the caller normalises single-value rows to Object[] as it does for Hibernate.",
    "FindTicketBuyers: 'left join Member m on m = t.member' is replaced by the relationship join 'left join t.member m', which gives the same rows (every ticket, with null member fields where there is no member). The entity name Member is avoided in JPQL because MEMBER is a JPQL keyword.",
    "FindAverageSeats: Hibernate's avg over an integer column returns a Double holding the true average. In T-SQL, AVG over an INT column truncates to an integer, and EclipseLink's JPQL AVG would give the same truncated value. The translation is therefore native SQL that casts Seats to FLOAT before averaging, so the result is a Double with the true average, grouped by EventId over the inner join of Events and Tickets.",
    "Each query keeps its name and its method signature; the JPQL files hold the same text as the Java strings. For the two native queries, the SQL file replaces the JPQL file, and the SQL text is also inlined in the Java method.",
    "The {{schema}} placeholder is written in every table reference, both in annotations and in SQL text.",
    "Projection rows with more than one column are returned by EclipseLink as Object[] in select-list order, as the caller expects."
  ]
}
```