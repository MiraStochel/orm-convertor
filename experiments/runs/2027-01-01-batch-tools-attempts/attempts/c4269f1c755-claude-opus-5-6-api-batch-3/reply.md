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
                select distinct m
                from Ticket t
                join t.member m
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```jpql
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
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery("""
                SELECT v.[Name] AS [Name]
                FROM [{{schema}}].[Venues] AS v
                WHERE v.[City] = N'Brno'
                UNION ALL
                SELECT x.[Title]
                FROM (
                    SELECT TOP (2) e.[Title]
                    FROM [{{schema}}].[Events] AS e
                    WHERE e.[Capacity] >= 500
                    ORDER BY e.[Title] DESC
                ) AS x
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
SELECT x.[Title]
FROM (
    SELECT TOP (2) e.[Title]
    FROM [{{schema}}].[Events] AS e
    WHERE e.[Capacity] >= 500
    ORDER BY e.[Title] DESC
) AS x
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
    "A system instruction about how to state time estimates; it has no bearing on this task and did not influence the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run; statements about the behaviour of Hibernate ORM 7.4.5 and EclipseLink 5.0.0 come from my own knowledge.",
    "findEventsWithGroupBookings: Hibernate ORM 6 and later removes repeated entity instances in memory when a query selects a single entity and its joins can repeat it, so an event with several matching tickets comes back once. EclipseLink returns one element per joined row, so the JPQL says 'select distinct'.",
    "findRegularBuyers: I assumed the same removal of repeated entities applies to 'select t.member', so each member is returned once, hence 'select distinct'. This is the least certain assumption: if Hibernate kept the repetitions here, 'distinct' would have to be removed. Tickets without a member are dropped by the inner join, as in Hibernate.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column without a join, so tickets without a member are returned with null. An explicit left join keeps those rows in EclipseLink; the foreign key guarantees the same values.",
    "findFeaturedNames: in HQL the trailing 'order by e.title desc limit 2' without parentheses belongs to the last branch of the union only (the alias e exists only there). The result is therefore every venue name in Brno plus the first two event titles. JPQL in EclipseLink has no LIMIT, so the query is native T-SQL with TOP (2) in a derived table.",
    "findFeaturedNames selects one column: as in Hibernate, each result element is expected to be the String itself, not an Object[] of length one.",
    "findTicketBuyers: 'left join Member m on m = t.member' is written as 'left join t.member m', which gives the same join condition and the same rows.",
    "findAverageSeats: Hibernate casts the integer argument of avg to double precision on SQL Server, while EclipseLink would send AVG over an INT column, which truncates to an integer. The query is native T-SQL with a cast to FLOAT(53), so the average is a Double with its fraction.",
    "No query has an order for its whole result in the source, so the order of the returned rows is taken as unspecified.",
    "With weaving off, EclipseLink loads the LAZY many-to-one associations eagerly; the annotations are kept as in the input, and the query results do not change.",
    "The JPQL and SQL files carry the name of the query class (for example FindTicketHolders.jpql). The two queries written as native SQL have a .sql file and no .jpql file."
  ]
}
```