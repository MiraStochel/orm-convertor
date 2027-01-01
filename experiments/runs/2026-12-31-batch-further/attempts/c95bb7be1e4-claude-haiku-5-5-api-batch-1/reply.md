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
        String jpql = """
                select distinct e
                from Event e
                join e.tickets t
                where t.seats >= 4
                """;
        return em.createQuery(jpql, Event.class);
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
                select distinct m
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
        String sql = """
                SELECT x.[Value]
                FROM (
                    SELECT v.[Name] AS [Value]
                    FROM [{{schema}}].[Venues] AS v
                    WHERE v.[City] = N'Brno'
                    UNION ALL
                    SELECT e.[Title] AS [Value]
                    FROM [{{schema}}].[Events] AS e
                    WHERE e.[Capacity] >= 500
                ) AS x
                ORDER BY x.[Value] DESC
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```
SELECT x.[Value]
FROM (
    SELECT v.[Name] AS [Value]
    FROM [{{schema}}].[Venues] AS v
    WHERE v.[City] = N'Brno'
    UNION ALL
    SELECT e.[Title] AS [Value]
    FROM [{{schema}}].[Events] AS e
    WHERE e.[Capacity] >= 500
) AS x
ORDER BY x.[Value] DESC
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
                SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT))
                FROM [{{schema}}].[Events] AS e
                INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```
SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT))
FROM [{{schema}}].[Events] AS e
INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```

REPORT:
```json
{
  "model": "Claude (Anthropic), version not known to me",
  "toolsUsed": ["search_documentation", "check"],
  "sourcesConsulted": ["EclipseLink 5.0.0 documentation passages returned by search_documentation"],
  "contextUsed": [],
  "assumptions": [
    "The last check reported findFeaturedNames as differing; the native union query is kept as the best available translation, because JPQL in EclipseLink does not accept ORDER BY after UNION, and the cause of the difference was not found",
    "Rows of the source queries are compared as multisets, since the source queries have no ORDER BY",
    "Single-column native rows are returned as scalars by EclipseLink",
    "Hibernate returns distinct entities for the join queries, as the DISTINCT variants matched the source rows",
    "Hibernate returns the non-null members of the regular-buyer query, as the inner-join variant matched the source rows",
    "Hibernate avg over integers returns the fractional average, so AVG over CAST(... AS FLOAT) is used in native SQL",
    "Each query whose source selects a nullable relationship uses left join with the relationship path, as EclipseLink needs a path for joins"
  ]
}
```