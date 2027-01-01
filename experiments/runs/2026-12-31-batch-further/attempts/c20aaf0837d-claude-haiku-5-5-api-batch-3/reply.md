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
                select m
                from Ticket t
                left join t.member m
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```jpql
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
                SELECT u.[Title]
                FROM (
                    SELECT v.[Name] AS [Title]
                    FROM [{{schema}}].[Venues] AS v
                    WHERE v.[City] = N'Brno'
                    UNION ALL
                    SELECT e.[Title] AS [Title]
                    FROM [{{schema}}].[Events] AS e
                    WHERE e.[Capacity] >= 500
                ) AS u
                ORDER BY u.[Title] DESC
                OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT u.[Title]
FROM (
    SELECT v.[Name] AS [Title]
    FROM [{{schema}}].[Venues] AS v
    WHERE v.[City] = N'Brno'
    UNION ALL
    SELECT e.[Title] AS [Title]
    FROM [{{schema}}].[Events] AS e
    WHERE e.[Capacity] >= 500
) AS u
ORDER BY u.[Title] DESC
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
                SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT)) AS [averageSeats]
                FROM [{{schema}}].[Events] AS e
                INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT)) AS [averageSeats]
FROM [{{schema}}].[Events] AS e
INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not supplied by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package BoxOffice of the input is kept for all classes; the entity classes are the input classes, unchanged, since their mapping already fits EclipseLink.",
    "FindFeaturedNames is written as native T-SQL: JPQL has no UNION, and the limit keyword is not JPQL. The ORDER BY is read as applying to the whole union result, as in the source, and it is rendered as OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY over a derived table. The rows are compared as single-column results.",
    "Ties in the ORDER BY on the title are resolved by the database collation SQL_Latin1_General_CP1_CI_AS; values that differ only in case or trailing spaces may come back in either order, as they may in the source.",
    "Single-item projections (FindFeaturedNames, the single-select JPQL queries) return scalar values, as JPA and Hibernate do; no Object[] wrapper is added, since the rows must not change. The caller is assumed to normalize scalar and Object[] rows.",
    "FindTicketHolders and FindTicketBuyers: the implicit path t.member.memberId and the ad hoc join 'left join Member m on m = t.member' are rewritten as 'left join t.member m', which keeps one row per ticket and yields null for tickets without a member, as the source does.",
    "FindRegularBuyers: 'select t.member' is rewritten as 'select m from Ticket t left join t.member m', so tickets without a member yield null entries, as Hibernate's left join for a select-clause path does.",
    "No DISTINCT is added to any query. Duplicate entities produced by the join in FindEventsWithGroupBookings are kept, as the source keeps them.",
    "FindAverageSeats is native T-SQL. AVG over an INT column yields an integer on SQL Server, so the seats are cast to FLOAT before averaging, assuming Hibernate 7.4.5 returns the Double average of integral arguments without truncation. The result is Object[] of Integer and Double.",
    "Lazy fetch flags are kept as in the input; without weaving EclipseLink may load to-one relationships eagerly, which does not change the rows returned.",
    "The JPQL file names follow the example form (the method name in PascalCase, without the Query suffix); the Java query files keep the input class names.",
    "The placeholder {{schema}} is written in every table reference, inside brackets in SQL text, and is left for replacement before compilation.",
    "Method, field and parameter names are kept as in the input, including the lowercase fields of the entities and the getCancelled/setCancelled accessors of Event."
  ]
}
```