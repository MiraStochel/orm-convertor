FILE: Venue.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.queries.ObjectLevelReadQuery;

public class FindEventsWithGroupBookings {
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        TypedQuery<Event> query = em.createQuery("""
                SELECT e
                FROM Event e
                JOIN e.tickets t
                WHERE t.seats >= 4
                """, Event.class);
        // Keep one result per matching ticket (no automatic DISTINCT), as Hibernate does.
        query.unwrap(ObjectLevelReadQuery.class).dontUseDistinct();
        return query;
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```sql
SELECT e
FROM Event e
JOIN e.tickets t
WHERE t.seats >= 4
```

FILE: FindTicketHolders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketHolders {
    public static Query findTicketHolders(EntityManager em) {
        return em.createQuery("""
                SELECT t.ticketId, m.memberId
                FROM Ticket t
                LEFT JOIN t.member m
                """);
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery
```sql
SELECT t.ticketId, m.memberId
FROM Ticket t
LEFT JOIN t.member m
```

FILE: FindRegularBuyers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindRegularBuyers {
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery("""
                SELECT m
                FROM Ticket t
                JOIN t.member m
                WHERE t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```sql
SELECT m
FROM Ticket t
JOIN t.member m
WHERE t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery("""
                SELECT v.[Name]
                FROM [{{schema}}].[Venues] v
                WHERE v.[City] = N'Brno'
                UNION ALL
                SELECT x.[Title]
                FROM (
                    SELECT TOP (2) e.[Title]
                    FROM [{{schema}}].[Events] e
                    WHERE e.[Capacity] >= 500
                    ORDER BY e.[Title] DESC
                ) x
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name]
FROM [{{schema}}].[Venues] v
WHERE v.[City] = N'Brno'
UNION ALL
SELECT x.[Title]
FROM (
    SELECT TOP (2) e.[Title]
    FROM [{{schema}}].[Events] e
    WHERE e.[Capacity] >= 500
    ORDER BY e.[Title] DESC
) x
```

FILE: FindTicketBuyers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        return em.createQuery("""
                SELECT t.ticketId, m.fullName
                FROM Ticket t
                LEFT JOIN t.member m
                """);
    }
}
```

FILE: FindTicketBuyers.jpql | JpqlQuery
```sql
SELECT t.ticketId, m.fullName
FROM Ticket t
LEFT JOIN t.member m
```

FILE: FindAverageSeats.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAverageSeats {
    public static Query findAverageSeats(EntityManager em) {
        return em.createNativeQuery("""
                SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT)) AS [averageSeats]
                FROM [{{schema}}].[Events] e
                INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT)) AS [averageSeats]
FROM [{{schema}}].[Events] e
INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically supplied the user's account email address as context; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date); it was ignored."
  ],
  "assumptions": [
    "Package changed from BoxOffice to Shop as the required form demands; class, property, query and method names are kept.",
    "findEventsWithGroupBookings: Hibernate 7 does not deduplicate entity results of a plain (non-fetch) collection join, so one Event per matching ticket is returned. To guarantee EclipseLink does not add an automatic DISTINCT for the to-many join, the query is unwrapped to ObjectLevelReadQuery and dontUseDistinct() is called. The query is not executed.",
    "findTicketHolders: Hibernate resolves t.member.memberId to the Tickets.MemberId foreign key column without a join, so tickets without a member appear with null. EclipseLink would use an inner join for this path, so the translation uses an explicit LEFT JOIN t.member m and selects m.memberId.",
    "findRegularBuyers: Hibernate treats the implicit join behind 'select t.member' as an inner join. Tickets without a member are therefore excluded, and duplicates are kept, one per ticket. The translation uses an explicit inner JOIN t.member m. The entity name Member is never written in JPQL, because MEMBER is a JPQL keyword.",
    "findFeaturedNames: In Hibernate's HQL grammar, the trailing 'order by e.title desc limit 2' binds to the last query of the union. The reference to alias e only resolves in that scope. So the result is all Brno venue names plus the top 2 event titles with capacity >= 500 by title descending. EclipseLink JPQL has no LIMIT, so the query is native T-SQL using a TOP (2) derived table. The union has no defined overall order. Each row is a single String scalar, as in Hibernate for a single select item.",
    "findTicketBuyers: the entity join 'left join Member m on m = t.member' is equivalent to the association left join 'LEFT JOIN t.member m', which EclipseLink handles reliably. That form is used instead.",
    "findAverageSeats: Hibernate 7 renders avg over an integer column on SQL Server as avg(cast(x as float)) and returns Double. EclipseLink would emit a plain AVG, and SQL Server computes integer AVG with truncation. The query is therefore native T-SQL using AVG(CAST(Seats AS FLOAT)), returning Object[] {Integer eventId, Double averageSeats}.",
    "For queries written as native SQL, only a .sql file (role SqlQuery) is provided beside the Java file, and no .jpql file, since no JPQL text is executed for them.",
    "LAZY to-one fetch is kept as in the input; without weaving, EclipseLink may load these associations eagerly, which does not change query rows."
  ]
}
```