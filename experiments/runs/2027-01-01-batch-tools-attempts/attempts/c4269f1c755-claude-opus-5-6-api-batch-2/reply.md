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
    // Hibernate filters duplicate entities out of an entity result; here DISTINCT does it.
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
```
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
    // Hibernate reads t.member.memberId from the foreign key column, so tickets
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
    // The implicit join of the source is an inner join, and Hibernate filters
    // duplicate entities out of an entity result; both are explicit here.
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery("""
                select distinct m
                from Ticket t
                join t.member m
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
select distinct m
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
    // In HQL the trailing "order by ... limit 2" belongs to the second branch of
    // the union only; EclipseLink's JPQL cannot express that, hence native SQL.
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery("""
                SELECT v.[Name] AS [Name]
                FROM [{{schema}}].[Venues] AS v
                WHERE v.[City] = N'Brno'
                UNION ALL
                SELECT f.[Title]
                FROM (
                    SELECT TOP (2) e.[Title]
                    FROM [{{schema}}].[Events] AS e
                    WHERE e.[Capacity] >= 500
                    ORDER BY e.[Title] DESC
                ) AS f
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name] AS [Name]
FROM [{{schema}}].[Venues] AS v
WHERE v.[City] = N'Brno'
UNION ALL
SELECT f.[Title]
FROM (
    SELECT TOP (2) e.[Title]
    FROM [{{schema}}].[Events] AS e
    WHERE e.[Capacity] >= 500
    ORDER BY e.[Title] DESC
) AS f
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
    // SQL Server's AVG over an INT column is an integer average. Hibernate casts the
    // argument to float; EclipseLink's JPQL AVG does not, hence native SQL with the cast.
    public static Query findAverageSeats(EntityManager em) {
        return em.createNativeQuery("""
                SELECT e.[EventId] AS [EventId], AVG(CAST(t.[Seats] AS FLOAT(53))) AS [averageSeats]
                FROM [{{schema}}].[Events] AS e
                INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId] AS [EventId], AVG(CAST(t.[Seats] AS FLOAT(53))) AS [averageSeats]
FROM [{{schema}}].[Events] AS e
INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied with the conversation about how to state time estimates (it gives a writing speed); it had no influence on the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run; the statements about Hibernate ORM 7.4.5 and EclipseLink 5.0.0 behaviour come from what I know of the two products.",
    "The package of the input, BoxOffice, is kept for all classes.",
    "findEventsWithGroupBookings: Hibernate ORM 6 and later removes duplicate entity instances from the result list of a query that selects one entity, also for a plain join. EclipseLink returns one element per joined row, so DISTINCT was added.",
    "findRegularBuyers: the implicit join of 'select t.member' is taken as an inner join, so tickets without a member add no null element. Hibernate's removal of duplicate entities is assumed to apply here too, so each member is returned once; this is the less certain of the two duplicate-removal assumptions.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column Tickets.MemberId without a join, so tickets without a member are returned with null. An explicit left join gives the same rows, because the foreign key constraint guarantees that the member exists.",
    "findTicketBuyers: the entity join 'left join Member m on m = t.member' was written as the equivalent association join 'left join t.member m'. This also avoids using the entity name Member, which is a reserved word in JPQL, in the FROM clause.",
    "findFeaturedNames: in HQL the trailing 'order by e.title desc limit 2' belongs to the last branch of the union, as the use of its alias e shows. The result is therefore every venue name in Brno plus at most two event titles. It is written as native SQL because EclipseLink's JPQL cannot order and limit a single union branch.",
    "findFeaturedNames selects one column, so EclipseLink returns each row as the plain String value rather than a one-element Object[]; the caller is assumed to accept this.",
    "findAverageSeats: Hibernate casts the argument of avg to float on SQL Server and returns a Double with the fraction. EclipseLink's JPQL AVG would give SQL Server's truncated integer average, so native SQL with an explicit cast to FLOAT(53) is used; the row is Object[] {Integer, Double}.",
    "The two native queries have an SqlQuery file and no JpqlQuery file, because they have no JPQL text. Query text files are named after the query class.",
    "No source query has an overall ORDER BY, so the order of the returned rows is taken as undefined.",
    "With weaving off, EclipseLink treats LAZY on the @ManyToOne associations as a hint and loads them eagerly with additional selects. The annotations are kept as in the input, and the returned rows are not affected."
  ]
}
```