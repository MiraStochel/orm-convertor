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

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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
                from Ticket t
                join t.event e
                where t.seats >= 4
                """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e
from Ticket t
join t.event e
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
        String jpql = """
                select m
                from Ticket t
                join t.member m
                where t.seats >= 2
                """;
        return em.createQuery(jpql, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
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
    public static Query findFeaturedNames(EntityManager em) {
        String sql = """
                SELECT v.[Name]
                FROM [{{schema}}].[Venues] AS v
                WHERE v.[City] = N'Brno'
                UNION ALL
                SELECT x.[Title]
                FROM (
                    SELECT e.[Title]
                    FROM [{{schema}}].[Events] AS e
                    WHERE e.[Capacity] >= 500
                    ORDER BY e.[Title] DESC
                    OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
                ) AS x
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name]
FROM [{{schema}}].[Venues] AS v
WHERE v.[City] = N'Brno'
UNION ALL
SELECT x.[Title]
FROM (
    SELECT e.[Title]
    FROM [{{schema}}].[Events] AS e
    WHERE e.[Capacity] >= 500
    ORDER BY e.[Title] DESC
    OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
) AS x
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
        String sql = """
                SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT)) AS averageSeats
                FROM [{{schema}}].[Events] AS e
                INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT)) AS averageSeats
FROM [{{schema}}].[Events] AS e
INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a 'userEmail' context item (the user's email address) as a system reminder; it was ignored, not used in the translation and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date) and an agent system prompt; it was ignored for the translation."
  ],
  "assumptions": [
    "Package: the input declares 'package BoxOffice;', so all files use 'package BoxOffice;' instead of the template name 'Shop' (the form says to use the input's namespace where it has one).",
    "findEventsWithGroupBookings: Hibernate 7 keeps duplicate Event rows for a plain (non-fetch) collection join, one per matching ticket. To avoid any automatic DISTINCT that EclipseLink may add for to-many (anyOf) joins, the query is rooted at Ticket and joins the many-to-one 't.event', which yields exactly one Event per ticket with seats >= 4 - the same multiset of rows.",
    "findTicketHolders: Hibernate 6+/7 renders 't.member.memberId' from the foreign-key column without joining Members, so tickets without a member appear with null. EclipseLink would inner-join for the path, so an explicit 'left join t.member m' is used; the FK constraint guarantees that m.memberId equals Tickets.MemberId.",
    "findRegularBuyers: the implicit join of 'select t.member' is an inner join in Hibernate 7, so tickets with a null member are excluded and duplicates (one Member per qualifying ticket) are kept; translated to an explicit inner 'join t.member m'.",
    "findFeaturedNames: per the Hibernate 7 HQL grammar, the trailing 'order by e.title desc limit 2' belongs to the second query of the union (that is also the only scope where alias 'e' resolves), so the result is all Brno venue names UNION ALL the top 2 event titles (capacity >= 500) by title descending. JPQL cannot limit one branch of a union, so it is written as native T-SQL; no .jpql file is supplied for this query, the .sql file takes its place. The overall order of the union is unspecified as in the source.",
    "findAverageSeats: Hibernate 7's SQL Server dialect casts integer arguments of avg to float, returning a Double with fractional value; plain JPQL AVG on an INT column in SQL Server would truncate. It is written as native T-SQL with AVG(CAST(Seats AS FLOAT)) so the values (Integer, Double) match exactly; no .jpql file is supplied for this query, the .sql file takes its place. The inner join keeps only events that have tickets, as in the source.",
    "findTicketBuyers: the entity join 'left join Member m on m = t.member' is equivalent to the association left join 'left join t.member m', which EclipseLink supports directly.",
    "Single-column queries (findFeaturedNames) return scalar String rows, as Hibernate does for a single select item.",
    "FetchType.LAZY on the many-to-one mappings is kept; without weaving EclipseLink loads them eagerly, which does not change the rows or attribute values.",
    "The 'Brno' literal is written as N'Brno' in T-SQL; the comparison result is the same for this ASCII value."
  ]
}
```