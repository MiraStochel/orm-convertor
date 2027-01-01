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
import jakarta.persistence.Query;

public class FindEventsWithGroupBookings {
    public static Query findEventsWithGroupBookings(EntityManager em) {
        return em.createNativeQuery("""
                SELECT [e].[EventId], [e].[VenueId], [e].[Title], [e].[StartsAt], [e].[Capacity], [e].[IsCancelled]
                FROM [{{schema}}].[Events] AS [e]
                INNER JOIN [{{schema}}].[Tickets] AS [t] ON [t].[EventId] = [e].[EventId]
                WHERE [t].[Seats] >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.sql | SqlQuery
```sql
SELECT [e].[EventId], [e].[VenueId], [e].[Title], [e].[StartsAt], [e].[Capacity], [e].[IsCancelled]
FROM [{{schema}}].[Events] AS [e]
INNER JOIN [{{schema}}].[Tickets] AS [t] ON [t].[EventId] = [e].[EventId]
WHERE [t].[Seats] >= 4;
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
```text
select t.ticketId, m.memberId
from Ticket t
left join t.member m
```

FILE: FindRegularBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRegularBuyers {
    public static Query findRegularBuyers(EntityManager em) {
        return em.createNativeQuery("""
                SELECT [m].[MemberId], [m].[FullName], [m].[City]
                FROM [{{schema}}].[Tickets] AS [t]
                LEFT JOIN [{{schema}}].[Members] AS [m] ON [m].[MemberId] = [t].[MemberId]
                WHERE [t].[Seats] >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.sql | SqlQuery
```sql
SELECT [m].[MemberId], [m].[FullName], [m].[City]
FROM [{{schema}}].[Tickets] AS [t]
LEFT JOIN [{{schema}}].[Members] AS [m] ON [m].[MemberId] = [t].[MemberId]
WHERE [t].[Seats] >= 2;
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery("""
                SELECT [x].[Value]
                FROM (
                    SELECT [v].[Name] AS [Value]
                    FROM [{{schema}}].[Venues] AS [v]
                    WHERE [v].[City] = N'Brno'
                    UNION ALL
                    SELECT [e].[Title] AS [Value]
                    FROM [{{schema}}].[Events] AS [e]
                    WHERE [e].[Capacity] >= 500
                ) AS [x]
                ORDER BY [x].[Value] DESC
                OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT [x].[Value]
FROM (
    SELECT [v].[Name] AS [Value]
    FROM [{{schema}}].[Venues] AS [v]
    WHERE [v].[City] = N'Brno'
    UNION ALL
    SELECT [e].[Title] AS [Value]
    FROM [{{schema}}].[Events] AS [e]
    WHERE [e].[Capacity] >= 500
) AS [x]
ORDER BY [x].[Value] DESC
OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY;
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
```text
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
                SELECT [e].[EventId], AVG(CAST([t].[Seats] AS FLOAT)) AS [AverageSeats]
                FROM [{{schema}}].[Events] AS [e]
                INNER JOIN [{{schema}}].[Tickets] AS [t] ON [t].[EventId] = [e].[EventId]
                GROUP BY [e].[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT [e].[EventId], AVG(CAST([t].[Seats] AS FLOAT)) AS [AverageSeats]
FROM [{{schema}}].[Events] AS [e]
INNER JOIN [{{schema}}].[Tickets] AS [t] ON [t].[EventId] = [e].[EventId]
GROUP BY [e].[EventId];
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not supplied to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package BoxOffice of the input is kept; the entity classes are translated unchanged in their mappings, because EclipseLink reads the jakarta.persistence annotations as they stand. Every table carries schema {{schema}}.",
    "Without weaving, EclipseLink does not honour LAZY on the ManyToOne and OneToMany mappings; this changes loading only, not the rows returned.",
    "FindEventsWithGroupBookings is now native T-SQL with Event as the result class, because the JPQL join returned other rows than Hibernate over the same data. Hibernate keeps one Event row per matching ticket (no DISTINCT, no fetch join), so the native INNER JOIN keeps one row per matching ticket as well. The SQL carries no ORDER BY, as the source has none.",
    "Because createNativeQuery(String, Class) returns Query, the entity-returning method FindEventsWithGroupBookings.findEventsWithGroupBookings returns Query, not TypedQuery<Event>. The caller reads Event instances from its result list.",
    "FindRegularBuyers is now native T-SQL with Member as the result class, because the JPQL entity selection returned other rows than Hibernate over the same data. The source selects t.member for each ticket with seats >= 2 and keeps one row per ticket, so duplicates of a member are kept. Hibernate renders the nullable to-one in the select clause as a left outer join, so a ticket without a member yields a null element; the LEFT JOIN keeps those tickets. The assumption is that EclipseLink returns null for a row whose Member primary key columns are all null; if it builds an empty Member instead, that difference remains.",
    "FindEventsWithGroupBookings and FindRegularBuyers have no .jpql file any more, because the executed text is native SQL; their .sql files take the place of the JpqlQuery files.",
    "FindTicketHolders, FindTicketBuyers: the implicit to-one navigations in the select clause (t.member.memberId, select t.member) and the entity join 'left join Member m on m = t.member' are rewritten as 'left join t.member m'. These two projections agreed with Hibernate in the check and are kept.",
    "FindFeaturedNames is native T-SQL, because JPQL has no UNION, no ORDER BY over a union and no LIMIT. The union is wrapped in a derived table; the sort key is the one combined column (the only column the union returns), sorted descending, and the top two rows are kept with OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY. The assumption is that the source's ORDER BY e.title refers to this combined column. This query is unchanged from the previous answer, because I could not identify a semantic difference from the source that would explain the check's result; if the difference persists, the cause most likely lies in how the source's ORDER BY over the union is resolved by Hibernate.",
    "FindFeaturedNames and FindAverageSeats have no .jpql file, because their JPQL form does not exist (the first) or does not give the source's value types (the second); their .sql file takes the place of the JpqlQuery file.",
    "FindAverageSeats is native T-SQL: AVG over an INT column in T-SQL returns an integer and truncates, while JPA and Hibernate return Double. The assumption is that Hibernate renders avg over an integer argument with a cast to double, so the value keeps its fraction. The argument is therefore cast to FLOAT (read as java.lang.Double). It agreed with Hibernate in the check and is unchanged.",
    "The projection queries with one select item (FindFeaturedNames) return scalar values in both providers, not Object[] rows; the caller is assumed to treat a single-column result accordingly.",
    "Each JavaQuery file that holds JPQL keeps its JPQL text inline in the createQuery call and also in its .jpql file, with the same text.",
    "Ordering and DATETIME2, BIT, DECIMAL and NVARCHAR mappings are left to the provider defaults; no converter, no schema generation and no configuration are added.",
    "The model name is given without a version because the interface did not state one."
  ]
}
```